def sorter():
  # ========== HARDWARE INITIALIZATION (Required by OnRobot) ==========
  # Basic robot setup
  tool_wrench_limit_disable()
  set_safety_mode_transition_hardness(1)
  set_tcp(p[0.0,-0.09,0.2165,0.524,0.0,0.0])
  set_tool_communication(True, 1000000, 2, 1, 1.5, 3.5)
  set_tool_voltage(24)
  set_gravity([0.0, 0.0, 9.82])
  set_target_payload(1.122000, [0.000000, -0.003800, 0.086500], [0.001865, 0.001865, 0.001865, 0.000000, 0.000000, 0.000000])
  
  # OnRobot connection setup
  on_conn_ip = "172.20.254.106"
  on_conn_xmlrpc = rpc_factory("xmlrpc", "http://172.20.254.106:41414")
  on_tool_xmlrpc = rpc_factory("xmlrpc", "http://172.20.254.106:41414")
  
  # RG2 Gripper variables
  global rg_Width = 0
  global rg_Depth = 0
  global rg_Busy = False
  global rg_Grip_detected = False
  
  # Vision system variables
  global eyes_workp_pose = p[0.0,0.0,0.0,0.0,0.0,0.0]
  global eyes_workp_type = -1
  global eyes_workp_cnt = 0
  
  
  # ========== WAYPOINT DEFINITIONS ==========
  global Waypoint_Home = p[.269878108705, -.645307609897, .359742709291, 2.070061567284, .030505652058, .004354482218]
  global Waypoint_Drop = p[.347036203791, -.406705469415, -.117174798730, -3.112408844798, .004248072513, -.053327000923]
  global Waypoint_Sort = p[-.206331968965, -.497838673522, -.064026522761, -2.613660637500, 1.335120535459, -.025721254140]
  
  # ========== HELPER FUNCTIONS ==========
  
  # Gripper control
  def rg_grip(width, force):
    retVal = on_tool_xmlrpc.rg_grip(0, width, force)
    while rg_Busy == True:
      sync()
    end
    return retVal
  end
  
  # Vision - Locate objects
  def eyes_locate(program_id):
    result = on_conn_xmlrpc.eye_run_process(program_id, get_actual_tool_flange_pose(), 1)
    return result
  end
  
  # Vision - Get workpiece position by type (1=Blue, 2=Red, 3=Green, 4=Yellow)
  def eyes_getworkpiecepose(workpiece_type):
    result = on_conn_xmlrpc.eye_get_valid_object(0, workpiece_type)
    return result
  end
  
  # Vision - Get workpiece count
  def eyes_getworkpiececount():
    result = on_conn_xmlrpc.eye_get_workpiece_count()
    return result
  end
  
  # Vision - Get workpiece type
  def eyes_getworkpiecetype():
    result = on_conn_xmlrpc.eye_get_workpiece_type()
    return result
  end
  
  # ========== CONVEYOR CONTROL THREAD ==========
  thread Conveyor_Control():
    while True:
      # Start conveyor (DO[7] = On)
      set_standard_digital_out(7, True)
      
      # Wait for sensor to detect block (DI[4] = High)
      while get_standard_digital_in(4) == False:
        sync()
      end
      
      # Stop conveyor (DO[7] = Off)
      set_standard_digital_out(7, False)
      
      # Wait for block to be removed (DI[4] = Low)
      while get_standard_digital_in(4) == True:
        sync()
      end
      
      sync()
    end
  end
  
  # Start conveyor control thread
  run Conveyor_Control()
  
  # ========== MAIN SORTING LOOP ==========
  while True:
    # Move to home position
    movej(Waypoint_Home, a=1.4, v=1.05)
    
    # Open gripper
    rg_grip(105.0, 40.0)
    
    # Run vision detection (program ID 15)
    eyes_cnt = eyes_locate(15)
    
    if eyes_cnt > 0:
      # Try to pick each color: Blue(1), Red(2), Green(3), Yellow(4)
      color_types = [1, 2, 3, 4]
      
      for color in color_types:
        # Get workpiece pose for this color
        eyes_workp_pose = eyes_getworkpiecepose(color)
        eyes_workp_type = eyes_getworkpiecetype()
        eyes_workp_cnt = eyes_getworkpiececount()
        
        if eyes_workp_type != -1:
          # Valid object found
          if pose_dist(eyes_workp_pose, p[0,0,0,0,0,0]) > 0.005:
            # Calculate approach position
            EyesPickAppr = pose_trans(eyes_workp_pose, p[0,0,-0.0,0,0,0])
            
            # Move to approach position
            set_tcp(p[0.0,-0.09,0.216485,0.523599,0.0,0.0])
            movej(EyesPickAppr, a=1.4, v=1.05)
            
            # Move down to pick
            movel(eyes_workp_pose, a=1.2, v=0.25)
            
            # Move to drop waypoint while moving
            movel(Waypoint_Drop, a=1.2, v=0.25)
            
            # Close gripper to grab
            rg_grip(0.0, 12.0)
            
            # Move to sort location
            movel(Waypoint_Sort, a=1.2, v=0.25)
            
            # Open gripper to release
            rg_grip(100.0, 40.0)
          end
        end
      end
    end
  end
end