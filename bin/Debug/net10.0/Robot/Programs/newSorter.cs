def sorter_min():

  textmsg("Sorter started")

  # --- Tool setup ---
  set_tcp(p[0.0,-0.09,0.2165,0.524,0.0,0.0])
  set_tool_voltage(24)
  set_tool_communication(True, 1000000, 2, 1, 1.5, 3.5)

  # --- OnRobot Compute Box (NOT robot IP) ---
  on_conn_ip = "172.20.254.106"
  on_tool_ip = "172.20.254.106"
  on_conn_xmlrpc = rpc_factory("xmlrpc", "http://172.20.254.106:41414")
  on_tool_xmlrpc = rpc_factory("xmlrpc", "http://172.20.254.106:41414")

  # --- Waypoints ---
  Waypoint_1_p = p[.269878108705, -.645307609897, .359742709291, 2.070061567284, .030505652058, .004354482218]
  Waypoint_1_q = [-0.589611832295553, -2.6837407551207484, 0.013413254414693654, -0.4288059037974854, 0.6173612475395203, 3.0978298187154785]
  Waypoint_2_p = p[.347036203791, -.406705469415, -.117174798730, -3.112408844798, .004248072513, -.053327000923]
  Waypoint_3_p = p[-.206331968965, -.497838673522, -.064026522761, -2.613660637500, 1.335120535459, -.025721254140]

  # --- Eyes helpers ---
  def eyes_locate(program_id, locate_limit=0):
    local result = -1
    while True:
      result = on_conn_xmlrpc.eye_run_process(program_id, get_actual_tool_flange_pose(), 1)
      if (result > 0):
        textmsg("Eyes locate success, count=", result)
        break
      end
      if (locate_limit == -1):
        textmsg("Eyes locate failed (single try)")
        break
      end
      sync()
    end
    return result
  end

  def eyes_getworkpiecepose(workpiece_type):
    local pose = on_conn_xmlrpc.eye_get_valid_object(0, workpiece_type)
    textmsg("Workpiece pose=", pose)
    return pose
  end

  # --- RG: simple non-blocking grip ---
  def rg_grip_simple(width_mm, force, tool_index=0, wait_s=0.6):
    textmsg("RG grip command: width=", width_mm, " force=", force)
    local ret = on_tool_xmlrpc.rg_grip(tool_index, width_mm + 0.0, force + 0.0)
    sleep(wait_s)
    return ret
  end

  # --- Motion params ---
  aJ = 1.3962634016
  vJ = 1.0471975512
  aL = 1.2
  vL = 0.25

  # --- Main loop ---
  while True:

    textmsg("Moving to home")
    movej(get_inverse_kin(Waypoint_1_p, qnear=Waypoint_1_q), a=aJ, v=vJ)

    eyes_cnt = eyes_locate(15, -1)   # Eyes program ID

    if (eyes_cnt > 0):

      wp = eyes_getworkpiecepose(1)  # type=1 (BLUE)

      if (pose_dist(wp, p[0,0,0,0,0,0]) > 0.005):

        textmsg("Picking object")

        approach = pose_trans(wp, p[0,0,-0.05,0,0,0])

        movej(approach, a=aJ, v=vJ)
        movel(wp, a=aL, v=vL)

        rg_grip_simple(0.0, 12.0)

        textmsg("Placing object in bin")
        movel(Waypoint_2_p, a=aL, v=vL)
        movel(Waypoint_3_p, a=aL, v=vL)

        rg_grip_simple(100.0, 40.0)

        textmsg("Cycle complete")

      else
        textmsg("Invalid pose returned from Eyes")
      end

    else
      textmsg("No objects found")
    end

    sync()
  end

end
