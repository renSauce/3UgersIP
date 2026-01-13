def sorter():
  #======    OnRobot Eye Globals    ======#
  
  global eyes_workp_pose=p[0.0,0.0,0.0,0.0,0.0,0.0]
  global eyes_workp_type=-1
  global eyes_workp_cnt=0
  eyes_cnt=0
  eyes_osd_cnt=0
  global eyes_lmk_pose=p[0.0,0.0,0.0,0.0,0.0,0.0]
  eyes_lmk_ok=False
  def get_eyes_workp_pose():
  return eyes_workp_pose
  end 
  def get_eyes_workp_type():
  return eyes_workp_type
  end 
  def get_eyes_workp_cnt():
  return eyes_workp_cnt
  end 
  def get_eyes_cnt():
  return eyes_cnt
  end 
  def get_eyes_lmk_pose():
  return eyes_lmk_pose
  end 
  def get_eyes_lmk_ok():
  return eyes_lmk_ok
  end 


#======    OnRobot Eye EyeLocate    ======#
  
  eyes_time_limit=0
  eyes_time_counter_running=False
  eyes_timed_out=False
  thread eyes_time_counter_thread():
  local time=0
  while eyes_time_counter_running and(time<eyes_time_limit):
  sleep(0.01)
  time=time+0.01
  end 
  eyes_timed_out=True
  end 
  def eyes_locate(program_id,locate_limit=0):
  local result=-1
  local using_time_limit=locate_limit>0 
  eyes_timed_out=False
  if using_time_limit:
  eyes_time_counter_running=True
  eyes_time_limit=locate_limit
  sync()
  time_thread=run eyes_time_counter_thread()
  sync()
  end 
  while True:
  result=on_conn_xmlrpc.eye_run_process(program_id,get_actual_tool_flange_pose(),1)
  if(result>0):
  if using_time_limit:
  eyes_time_counter_running=False 
  join time_thread 
  kill time_thread
  end 
  break
  end 
  if eyes_timed_out:
  kill time_thread
  break
  end
  if locate_limit==-1:
  break
  end
  end 
  return result
  end 
  def eyes_getworkpiecepose(workpiece_type):
  local result=on_conn_xmlrpc.eye_get_valid_object(0,workpiece_type)
  return result
  end 
  def eyes_getworkpiececount():
  local result=on_conn_xmlrpc.eye_get_workpiece_count()
  return result
  end 
  def eyes_getworkpiecetype():
  local result=on_conn_xmlrpc.eye_get_workpiece_type()
  return result
  end 
  def eyes_test_pick(program_id,workpiece_type):
  local result=eyes_locate(program_id,-1)
  if(result>0):
  local workpiece_pose=eyes_getworkpiecepose(workpiece_type)
  if(pose_dist(workpiece_pose,p[0,0,0,0,0,0])>0.005):
  local initial_pose=get_actual_tool_flange_pose()
  local approach_pose=pose_trans(workpiece_pose,p[0,0,-0.1,0,0,0])
  movej(approach_pose,a=1.3962634015954636,v=1.0471975511965976)
  movel(workpiece_pose,a=1.2,v=0.25)
  movel(approach_pose,a=1.2,v=0.25)
  set_tcp(p[0,0,0,0,0,0])
  movej(initial_pose,a=1.3962634015954636,v=1.0471975511965976)
  end
  end
  on_conn_xmlrpc.eye_start_process(program_id)
  end
  def eyes_getcamviewpose(program_id):
  local result=on_conn_xmlrpc.eye_get_cameraview_pose(program_id,1)
  return result
  end 
  def eyes_move_to_camera_view(program_id,acceleration,speed):
  eyes_cv_pose=eyes_getcamviewpose(program_id)
  if pose_dist(eyes_cv_pose,p[0,0,0,0,0,0])>0.005:
  local initialTcp=get_tcp_offset()
  set_tcp(p[0,0,0,0,0,0])
  movej(eyes_cv_pose,a=acceleration,v=speed)
  set_tcp(initialTcp)
  end
  end
  
  #======    End of OnRobot Eye EyeLocate    ======#
  #======    OnRobot Eye EyeLocate Messages    ======#
  
  eyes_locate_message_title="OnRobot - Eyes Locate"
  eyes_locate_message_1="Error running the selected program."
  eyes_locate_message_2="Error retrieving the latest valid pose of the workpiece."
  eyes_locate_message_3="Error retrieving the number of detected workpieces."
  
  #======    End of OnRobot Eye EyeLocate Messages    ======#
  #======    OnRobot Eye EyeSendPose    ======#
  
  def eyes_sendrobotpose():
  local result=on_conn_xmlrpc.eye_calibrate(get_actual_tool_flange_pose(),1)
  local result2=on_conn_xmlrpc.eye_set_cameraview_pose(get_actual_tool_flange_pose(),1)
  return(result and result2)
  end 
  
  #======    End of OnRobot Eye EyeSendPose    ======#
  
  #======    End of OnRobot RG Run    ======# START
  # end: URCap Installation Node
  step_count_b93b391d_2a73_430a_b5b3_63453aa8ff51 = 0.0
  thread Step_Counter_Thread_493bfbe9_cb8a_46d4_ba34_385afc693ffa():
    while (True):
      step_count_b93b391d_2a73_430a_b5b3_63453aa8ff51 = step_count_b93b391d_2a73_430a_b5b3_63453aa8ff51 + 1.0
      sync()
    end
  end
  run Step_Counter_Thread_493bfbe9_cb8a_46d4_ba34_385afc693ffa()
  global EyesPickAppr=p[0.0,0.0,0.0,0.0,0.0,0.0]
  global EyesPickPose=p[0.0,0.0,0.0,0.0,0.0,0.0]
  global EyesWorkpCount=-1
  global EyesWorkpPose=p[0.0,0.0,0.0,0.0,0.0,0.0]
  global EyesWorkpiece=-1
  global Waypoint_1_p=p[.269878108705, -.645307609897, .359742709291, 2.070061567284, .030505652058, .004354482218]
  global Waypoint_1_q=[-0.589611832295553, -2.6837407551207484, 0.013413254414693654, -0.4288059037974854, 0.6173612475395203, 3.0978298187154785]
  global Waypoint_2_p=p[.347036203791, -.406705469415, -.117174798730, -3.112408844798, .004248072513, -.053327000923]
  global Waypoint_2_q=[2.0723862934375643, -0.5560802805766105, 1.1593227803249206, -2.629513160583304, -1.775710567847181, 3.6098294409230856]
  global Waypoint_3_p=p[-.206331968965, -.497838673522, -.064026522761, -2.613660637500, 1.335120535459, -.025721254140]
  global Waypoint_3_q=[0.9848546981811523, -0.3605073255351581, 0.38835555711855463, -1.8880707226195295, -1.751460377370016, 3.4555959701538086]
  $ 71 "Thread_1"
  thread Thread_1():
    while (True):
      $ 72 "Set DO[7]=On"
      set_standard_digital_out(7, True)
      $ 73 "Wait DI[4]=HI"
      while (get_standard_digital_in(4) == False):
        sync()
      end
      $ 74 "Set DO[7]=Off"
      set_standard_digital_out(7, False)
      $ 75 "Wait DI[4]=LO"
      while (get_standard_digital_in(4) == True):
        sync()
      end
      $ 76 "sync()"
      sync()
    end
  end
  threadId_Thread_1 = run Thread_1()
  while (True):
    $ 2 "Robot Program"
    $ 3 "MoveJ"
    $ 4 "Waypoint_1" "breakAfter"
    movej(get_inverse_kin(Waypoint_1_p, qnear=Waypoint_1_q), a=1.3962634015954636, v=1.0471975511965976)
    # begin: URCap Program Node
    #   Source: OnRobot, 6.4.1, OnRobot A/S
    #   Type: RG Grip
    $ 5 "RG Grip"
on_return = rg_grip(105.0, 40.0, tool_index = 0, blocking = True, depth_comp = False, popupmsg = True)
rg_payload_set(mass = 0.0, tool_index = 0, use_guard = True)
    # end: URCap Program Node
    # begin: URCap Program Node
    #   Source: OnRobot, 6.4.1, OnRobot A/S
    #   Type: Eyes Locate
    $ 6 "Eyes Locate"
    eyes_cnt = 0
    eyes_cnt = eyes_locate(15, -1)
    if (eyes_cnt > 0):
      eyes_workp_cnt = eyes_cnt
      # begin: URCap Program Node
      #   Source: OnRobot, 6.4.1, OnRobot A/S
      #   Type: Eyes Get Workpiece
      $ 7 "Eyes Get Workpiece" "noBreak"
      eyes_workp_type = -1
      eyes_workp_cnt = -1
      eyes_workp_pose = p[0,0,0,0,0,0]
      eyes_workp_pose = eyes_getworkpiecepose(1)
      eyes_workp_type = eyes_getworkpiecetype()
      eyes_workp_matc = eyes_getworkpiecematch()
      eyes_workp_eval = eyes_getworkpieceeval()
      eyes_workp_cnt = eyes_getworkpiececount()
      if (eyes_workp_type != -1):
        $ 8 "EyesWorkpCount≔eyes_workp_cnt" "noBreak"
        global EyesWorkpCount=eyes_workp_cnt
        $ 9 "EyesWorkpPose≔eyes_workp_pose" "noBreak"
        global EyesWorkpPose=eyes_workp_pose
        $ 10 "EyesWorkpiece≔eyes_workp_type" "noBreak"
        global EyesWorkpiece=eyes_workp_type
        $ 11 "Commands" "noBreak"
        # begin: URCap Program Node
        #   Source: OnRobot, 6.4.1, OnRobot A/S
        #   Type: Eyes Pick
        $ 12 "Eyes Pick" "noBreak"
        if (pose_dist(EyesWorkpPose, p[0,0,0,0,0,0]) > 0.005):
          global EyesPickPose=EyesWorkpPose
          global EyesPickAppr=pose_trans(EyesWorkpPose, p[0,0, -0.0,0,0,0])
          $ 13 "MoveJ" "noBreak"
          $ 14 "EyesPickAppr" "noBreak"
          set_tcp(p[0.0,-0.09,0.216485,0.523599,0.0,0.0])
          movej(EyesPickAppr, a=1.3962634015954636, v=1.0471975511965976)
          $ 15 "MoveL" "noBreak"
          $ 16 "EyesPickPose" "noBreak"
          global move_thread_flag_16=0
          thread move_thread_16():
            enter_critical
            move_thread_flag_16 = 1
            set_tcp(p[0.0,-0.09,0.216485,0.523599,0.0,0.0])
            movel(EyesPickPose, a=1.2, v=0.25)
            move_thread_flag_16 = 2
            exit_critical
          end
          move_thread_flag_16 = 0
          move_thread_han_16 = run move_thread_16()
          while (True):
            sleep(1.0E-10)
            if (move_thread_flag_16 > 1):
              join move_thread_han_16
              $ 17 "Until (reached_waypoint)" "noBreak"
              $ 18 "Waypoint_2" "noBreak"
              set_tcp(p[0.0,-0.09,0.216485,0.523599,0.0,0.0])
              movel(Waypoint_2_p, a=1.2, v=0.25)
              break
            end
            sync()
          end
          # begin: URCap Program Node
          #   Source: OnRobot, 6.4.1, OnRobot A/S
          #   Type: RG Grip
          $ 19 "RG Grip" "noBreak"
on_return = rg_grip(0.0, 12.0, tool_index = 0, blocking = True, depth_comp = False, popupmsg = True)
rg_payload_set(mass = 0.0, tool_index = 0, use_guard = True)
          # end: URCap Program Node
          $ 20 "MoveL" "noBreak"
          $ 21 "Waypoint_3" "noBreak"
          set_tcp(p[0.0,-0.09,0.216485,0.523599,0.0,0.0])
          movel(Waypoint_3_p, a=1.2, v=0.25)
          # begin: URCap Program Node
          #   Source: OnRobot, 6.4.1, OnRobot A/S
          #   Type: RG Grip
          $ 22 "RG Grip" "noBreak"
on_return = rg_grip(100.0, 40.0, tool_index = 0, blocking = True, depth_comp = False, popupmsg = True)
rg_payload_set(mass = 0.0, tool_index = 0, use_guard = True)
          # end: URCap Program Node
        end
        # end: URCap Program Node
      end
      # end: URCap Program Node
      # begin: URCap Program Node
      #   Source: OnRobot, 6.4.1, OnRobot A/S
      #   Type: Eyes Get Workpiece
      $ 23 "Eyes Get Workpiece" "noBreak"
      eyes_workp_type = -1
      eyes_workp_cnt = -1
      eyes_workp_pose = p[0,0,0,0,0,0]
      eyes_workp_pose = eyes_getworkpiecepose(2)
      eyes_workp_type = eyes_getworkpiecetype()
      eyes_workp_matc = eyes_getworkpiecematch()
      eyes_workp_eval = eyes_getworkpieceeval()
      eyes_workp_cnt = eyes_getworkpiececount()
      if (eyes_workp_type != -1):
        $ 24 "EyesWorkpCount≔eyes_workp_cnt" "noBreak"
        global EyesWorkpCount=eyes_workp_cnt
        $ 25 "EyesWorkpPose≔eyes_workp_pose" "noBreak"
        global EyesWorkpPose=eyes_workp_pose
        $ 26 "EyesWorkpiece≔eyes_workp_type" "noBreak"
        global EyesWorkpiece=eyes_workp_type
        $ 27 "Commands" "noBreak"
        # begin: URCap Program Node
        #   Source: OnRobot, 6.4.1, OnRobot A/S
        #   Type: Eyes Pick
        $ 28 "Eyes Pick" "noBreak"
        if (pose_dist(EyesWorkpPose, p[0,0,0,0,0,0]) > 0.005):
          global EyesPickPose=EyesWorkpPose
          global EyesPickAppr=pose_trans(EyesWorkpPose, p[0,0, -0.0,0,0,0])
          $ 29 "MoveJ" "noBreak"
          $ 30 "EyesPickAppr" "noBreak"
          set_tcp(p[0.0,-0.09,0.216485,0.523599,0.0,0.0])
          movej(EyesPickAppr, a=1.3962634015954636, v=1.0471975511965976)
          $ 31 "MoveL" "noBreak"
          $ 32 "EyesPickPose" "noBreak"
          global move_thread_flag_32=0
          thread move_thread_32():
            enter_critical
            move_thread_flag_32 = 1
            set_tcp(p[0.0,-0.09,0.216485,0.523599,0.0,0.0])
            movel(EyesPickPose, a=1.2, v=0.25)
            move_thread_flag_32 = 2
            exit_critical
          end
          move_thread_flag_32 = 0
          move_thread_han_32 = run move_thread_32()
          while (True):
            sleep(1.0E-10)
            if (move_thread_flag_32 > 1):
              join move_thread_han_32
              $ 33 "Until (reached_waypoint)" "noBreak"
              $ 34 "Waypoint_2" "noBreak"
              set_tcp(p[0.0,-0.09,0.216485,0.523599,0.0,0.0])
              movel(Waypoint_2_p, a=1.2, v=0.25)
              break
            end
            sync()
          end
          # begin: URCap Program Node
          #   Source: OnRobot, 6.4.1, OnRobot A/S
          #   Type: RG Grip
          $ 35 "RG Grip" "noBreak"
on_return = rg_grip(0.0, 12.0, tool_index = 0, blocking = True, depth_comp = False, popupmsg = True)
rg_payload_set(mass = 0.0, tool_index = 0, use_guard = True)
          # end: URCap Program Node
          $ 36 "MoveL" "noBreak"
          $ 37 "Waypoint_3" "noBreak"
          set_tcp(p[0.0,-0.09,0.216485,0.523599,0.0,0.0])
          movel(Waypoint_3_p, a=1.2, v=0.25)
          # begin: URCap Program Node
          #   Source: OnRobot, 6.4.1, OnRobot A/S
          #   Type: RG Grip
          $ 38 "RG Grip" "noBreak"
on_return = rg_grip(100.0, 40.0, tool_index = 0, blocking = True, depth_comp = False, popupmsg = True)
rg_payload_set(mass = 0.0, tool_index = 0, use_guard = True)
          # end: URCap Program Node
        end
        # end: URCap Program Node
      end
      # end: URCap Program Node
      # begin: URCap Program Node
      #   Source: OnRobot, 6.4.1, OnRobot A/S
      #   Type: Eyes Get Workpiece
      $ 39 "Eyes Get Workpiece" "noBreak"
      eyes_workp_type = -1
      eyes_workp_cnt = -1
      eyes_workp_pose = p[0,0,0,0,0,0]
      eyes_workp_pose = eyes_getworkpiecepose(3)
      eyes_workp_type = eyes_getworkpiecetype()
      eyes_workp_matc = eyes_getworkpiecematch()
      eyes_workp_eval = eyes_getworkpieceeval()
      eyes_workp_cnt = eyes_getworkpiececount()
      if (eyes_workp_type != -1):
        $ 40 "EyesWorkpCount≔eyes_workp_cnt" "noBreak"
        global EyesWorkpCount=eyes_workp_cnt
        $ 41 "EyesWorkpPose≔eyes_workp_pose" "noBreak"
        global EyesWorkpPose=eyes_workp_pose
        $ 42 "EyesWorkpiece≔eyes_workp_type" "noBreak"
        global EyesWorkpiece=eyes_workp_type
        $ 43 "Commands" "noBreak"
        # begin: URCap Program Node
        #   Source: OnRobot, 6.4.1, OnRobot A/S
        #   Type: Eyes Pick
        $ 44 "Eyes Pick" "noBreak"
        if (pose_dist(EyesWorkpPose, p[0,0,0,0,0,0]) > 0.005):
          global EyesPickPose=EyesWorkpPose
          global EyesPickAppr=pose_trans(EyesWorkpPose, p[0,0, -0.0,0,0,0])
          $ 45 "MoveJ" "noBreak"
          $ 46 "EyesPickAppr" "noBreak"
          set_tcp(p[0.0,-0.09,0.216485,0.523599,0.0,0.0])
          movej(EyesPickAppr, a=1.3962634015954636, v=1.0471975511965976)
          $ 47 "MoveL" "noBreak"
          $ 48 "EyesPickPose" "noBreak"
          global move_thread_flag_48=0
          thread move_thread_48():
            enter_critical
            move_thread_flag_48 = 1
            set_tcp(p[0.0,-0.09,0.216485,0.523599,0.0,0.0])
            movel(EyesPickPose, a=1.2, v=0.25)
            move_thread_flag_48 = 2
            exit_critical
          end
          move_thread_flag_48 = 0
          move_thread_han_48 = run move_thread_48()
          while (True):
            sleep(1.0E-10)
            if (move_thread_flag_48 > 1):
              join move_thread_han_48
              $ 49 "Until (reached_waypoint)" "noBreak"
              $ 50 "Waypoint_2" "noBreak"
              set_tcp(p[0.0,-0.09,0.216485,0.523599,0.0,0.0])
              movel(Waypoint_2_p, a=1.2, v=0.25)
              break
            end
            sync()
          end
          # begin: URCap Program Node
          #   Source: OnRobot, 6.4.1, OnRobot A/S
          #   Type: RG Grip
          $ 51 "RG Grip" "noBreak"
on_return = rg_grip(0.0, 12.0, tool_index = 0, blocking = True, depth_comp = False, popupmsg = True)
rg_payload_set(mass = 0.0, tool_index = 0, use_guard = True)
          # end: URCap Program Node
          $ 52 "MoveL" "noBreak"
          $ 53 "Waypoint_3" "noBreak"
          set_tcp(p[0.0,-0.09,0.216485,0.523599,0.0,0.0])
          movel(Waypoint_3_p, a=1.2, v=0.25)
          # begin: URCap Program Node
          #   Source: OnRobot, 6.4.1, OnRobot A/S
          #   Type: RG Grip
          $ 54 "RG Grip" "noBreak"
on_return = rg_grip(100.0, 40.0, tool_index = 0, blocking = True, depth_comp = False, popupmsg = True)
rg_payload_set(mass = 0.0, tool_index = 0, use_guard = True)
          # end: URCap Program Node
        end
        # end: URCap Program Node
      end
      # end: URCap Program Node
      # begin: URCap Program Node
      #   Source: OnRobot, 6.4.1, OnRobot A/S
      #   Type: Eyes Get Workpiece
      $ 55 "Eyes Get Workpiece" "noBreak"
      eyes_workp_type = -1
      eyes_workp_cnt = -1
      eyes_workp_pose = p[0,0,0,0,0,0]
      eyes_workp_pose = eyes_getworkpiecepose(4)
      eyes_workp_type = eyes_getworkpiecetype()
      eyes_workp_matc = eyes_getworkpiecematch()
      eyes_workp_eval = eyes_getworkpieceeval()
      eyes_workp_cnt = eyes_getworkpiececount()
      if (eyes_workp_type != -1):
        $ 56 "EyesWorkpCount≔eyes_workp_cnt" "noBreak"
        global EyesWorkpCount=eyes_workp_cnt
        $ 57 "EyesWorkpPose≔eyes_workp_pose" "noBreak"
        global EyesWorkpPose=eyes_workp_pose
        $ 58 "EyesWorkpiece≔eyes_workp_type" "noBreak"
        global EyesWorkpiece=eyes_workp_type
        $ 59 "Commands" "noBreak"
        # begin: URCap Program Node
        #   Source: OnRobot, 6.4.1, OnRobot A/S
        #   Type: Eyes Pick
        $ 60 "Eyes Pick" "noBreak"
        if (pose_dist(EyesWorkpPose, p[0,0,0,0,0,0]) > 0.005):
          global EyesPickPose=EyesWorkpPose
          global EyesPickAppr=pose_trans(EyesWorkpPose, p[0,0, -0.0,0,0,0])
          $ 61 "MoveJ" "noBreak"
          $ 62 "EyesPickAppr" "noBreak"
          set_tcp(p[0.0,-0.09,0.216485,0.523599,0.0,0.0])
          movej(EyesPickAppr, a=1.3962634015954636, v=1.0471975511965976)
          $ 63 "MoveL" "noBreak"
          $ 64 "EyesPickPose" "noBreak"
          global move_thread_flag_64=0
          thread move_thread_64():
            enter_critical
            move_thread_flag_64 = 1
            set_tcp(p[0.0,-0.09,0.216485,0.523599,0.0,0.0])
            movel(EyesPickPose, a=1.2, v=0.25)
            move_thread_flag_64 = 2
            exit_critical
          end
          move_thread_flag_64 = 0
          move_thread_han_64 = run move_thread_64()
          while (True):
            sleep(1.0E-10)
            if (move_thread_flag_64 > 1):
              join move_thread_han_64
              $ 65 "Until (reached_waypoint)" "noBreak"
              $ 66 "Waypoint_2" "noBreak"
              set_tcp(p[0.0,-0.09,0.216485,0.523599,0.0,0.0])
              movel(Waypoint_2_p, a=1.2, v=0.25)
              break
            end
            sync()
          end
          # begin: URCap Program Node
          #   Source: OnRobot, 6.4.1, OnRobot A/S
          #   Type: RG Grip
          $ 67 "RG Grip" "noBreak"
on_return = rg_grip(0.0, 12.0, tool_index = 0, blocking = True, depth_comp = False, popupmsg = True)
rg_payload_set(mass = 0.0, tool_index = 0, use_guard = True)
          # end: URCap Program Node
          $ 68 "MoveL" "noBreak"
          $ 69 "Waypoint_3" "noBreak"
          set_tcp(p[0.0,-0.09,0.216485,0.523599,0.0,0.0])
          movel(Waypoint_3_p, a=1.2, v=0.25)
          # begin: URCap Program Node
          #   Source: OnRobot, 6.4.1, OnRobot A/S
          #   Type: RG Grip
          $ 70 "RG Grip" "noBreak"
on_return = rg_grip(100.0, 40.0, tool_index = 0, blocking = True, depth_comp = False, popupmsg = True)
rg_payload_set(mass = 0.0, tool_index = 0, use_guard = True)
          # end: URCap Program Node
        end
        # end: URCap Program Node
      end
      # end: URCap Program Node
    end
    # end: URCap Program Node
  end
end
