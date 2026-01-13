def sorter():
  tool_wrench_limit_disable()
  set_safety_mode_transition_hardness(1)
  set_standard_analog_input_domain(0, 1)
  set_standard_analog_input_domain(1, 1)
  set_tool_analog_input_domain(0, 1)
  set_tool_analog_input_domain(1, 1)
  set_analog_outputdomain(0, 0)
  set_analog_outputdomain(1, 0)
  set_input_actions_to_default()
  set_tcp(p[0.0,-0.09,0.2165,0.524,0.0,0.0])
  set_tool_communication(True, 1000000, 2, 1, 1.5, 3.5)
  set_tool_output_mode(0)
  set_tool_digital_output_mode(0, 1)
  set_tool_digital_output_mode(1, 1)
  set_tool_voltage(24)
  set_gravity([0.0, 0.0, 9.82])
  motion_version_set(1)
  set_target_payload(1.122000, [0.000000, -0.003800, 0.086500], [0.001865, 0.001865, 0.001865, 0.000000, 0.000000, 0.000000])
  # begin: URCap Installation Node
  #   Source: UR Connect, 2.3.3, Universal Robots
  #   Type: UR Connect
  # end: URCap Installation Node
  # begin: URCap Installation Node
  #   Source: OnRobot, 6.4.1, OnRobot A/S
  #   Type: OnRobot Setup
  sleep(1.0)
  if (False):
    global eyes_lmk_ok = 0
    global eyes_workp_cnt = 0
    global eyes_workp_pose = 0
    global eyes_workp_type = 0
    global rg_Busy = 0
    global rg_Depth = 0
    global rg_DepthRel = 0
    global rg_Grip_detected = 0
    global rg_Width = 0
  end
  ON_CONN_SHIFT_BOOL = 64
  ON_CONN_SHIFT_INT = 24
  ON_CONN_SHIFT_FLOAT = 24
  ON_CONN_REG_SUM_BOOL = 7
  ON_CONN_REG_SUM_INT = 4
  ON_CONN_REG_SUM_FLOAT = 3
  ON_TOOL_SHIFT_BOOL = 64
  ON_TOOL_SHIFT_INT = 25
  ON_TOOL_SHIFT_FLOAT = 24
  ON_TOOL_SHIFT_BOOL_ARR = [64, 71, 71]
  ON_TOOL_SHIFT_INT_ARR = [25, 28, 28]
  ON_TOOL_SHIFT_FLOAT_ARR = [24, 27, 27]
  ON_TOOL_REG_SUM_BOOL = 7
  ON_TOOL_REG_SUM_INT = 3
  ON_TOOL_REG_SUM_FLOAT = 3
  ON_REGISTERS_SPEEDL_FLOAT = 0
  ON_REG_USE_TOOL = False
  ON_DI_PRIMARY = 1
  ON_DI_SECONDARY = 2
  ON_DI_DUAL = 3
  on_conn_ip = "172.20.254.106"
  on_tool_ip = "172.20.254.106"
  on_device_socket_port = 51234
  on_conn_xmlrpc = rpc_factory("xmlrpc", "http://172.20.254.106:41414")
  on_tool_xmlrpc = rpc_factory("xmlrpc", "http://172.20.254.106:41414")
  ON_DEBUG_LOG = False
  on_isMetric = True
  on_toolConnector = False
  on_ioqc = False
  on_devices = 2
  on_gripper = [False, False, False]
  on_custom_tcp_enabled = False
  speedlTime = 0.002
  rg_index = 0
  on_gripper[rg_index] = True
  #======    OnRobot Globals    ======#
  
  ON_ZEROPOSE=p[0.0,0.0,0.0,0.0,0.0,0.0]
  ON_ZEROFRAME=p[0.0,0.0,0.0,0.0,0.0,0.0]
  ON_ZERO6D=[0.0,0.0,0.0,0.0,0.0,0.0]
  ON_DEFAULT_TRANSITION_TIME=0.15
  global on_return=0
  on_speedL=ON_ZERO6D
  on_speedBase=ON_ZERO6D
  on_speedCB=ON_ZERO6D
  on_speedGecko=ON_ZERO6D
  on_RTDE_error=0
  on_RTDE_tool_error=0
  on_dataProcess_thrd=0
  ON_DEVICE_ID_MISSING=0
  ON_INIT_WATCHDOG_HZ=5
  ON_INIT_TIMEOUT=2000
  on_robot_TCP_offset=ON_ZEROFRAME
  on_tcp_offset_actual=ON_ZEROFRAME
  on_cog_actual=ON_ZEROFRAME
  on_mass_actual=0.0
  on_transition_time=ON_DEFAULT_TRANSITION_TIME
  on_robot_mount=[0.0,0.0]
  
  #======    End of OnRobot Globals    ======#
  #======    OnRobot CB Globals    ======#
  
  cb_dataRead_thrd=0
  on_speedCB=ON_ZERO6D
  
  #======    End of OnRobot CB Globals    ======#
  #======    OnRobot Eye Globals    ======#
  
  global eyes_workp_pose=p[0.0,0.0,0.0,0.0,0.0,0.0]
  global eyes_workp_type=-1
  global eyes_workp_cnt=0
  eyes_cnt=0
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
  
  #======    End of OnRobot Eye Globals    ======#
  #======    OnRobot RG Globals    ======#
  
  RG_DEVICE_ID_RG2=32
  RG_DEVICE_ID_RG6=33
  if ON_DEBUG_LOG:
  textmsg("RG Dual: False, Index: ",rg_index)
  if False:
  rg_index=-1
  end 
  end 
  rg_Width_arr=[0,0,0]
  rg_Depth_arr=[0,0,0]
  rg_DepthRel_arr=[0,0,0]
  rg_product_code_arr=[0,0,0]
  rg_device_id_arr=[0,0,0]
  rg_Status_arr=[0,0,0]
  rg_Grip_detected_arr=[False,False,False]
  rg_Busy_arr=[False,False,False]
  rg_S1_pushed_arr=[False,False,False]
  rg_S1_triggered_arr=[False,False,False]
  rg_S2_pushed_arr=[False,False,False]
  rg_S2_triggered_arr=[False,False,False]
  rg_Safety_error_arr=[False,False,False]
  rg_Depth_prev_arr=[0,0,0]
  rg_mounting_angle_arr=[0,0,0]
  rg_fingertip_arr=[0,0,0]
  rg_Grip_guard_arr=[False,False,False]
  
  rg_Width=0
  rg_Depth=0
  rg_DepthRel=0
  rg_Busy=False
  rg_Grip_detected=False
  def get_rg_Width():
  return rg_Width
  end 
  def get_rg_Depth():
  return rg_Depth
  end 
  def get_rg_DepthRel():
  return rg_DepthRel
  end 
  def get_rg_Busy():
  return rg_Busy
  end 
  def get_rg_Grip_detected():
  return rg_Grip_detected
  end 
  
  rg2_mount_bracket_offset=35.0/1000.0
  rg2_mount_body_offset=p[0.0,0.0,0.180,0.0,0.0,0.0]
  rg2_mount_cog_offset=p[0.0,0.0,0.065,0.0,0.0,0.0]
  rg6_mount_bracket_offset=35.0/1000.0
  rg6_mount_body_offset=p[0.0,0.0,0.230,0.0,0.0,0.0]
  rg6_mount_cog_offset=p[0.0,0.0,0.080,0.0,0.0,0.0]
  

  
  #======    End of OnRobot Eye Interface    ======#
  #======    OnRobot RG Interface    ======#
  
  rg_dataRead_running=False
  def rg_dataRead_RTDE(tool_index):
  local reg_offset_bool=ON_TOOL_SHIFT_BOOL_ARR[tool_index]
  local reg_offset_int=ON_TOOL_SHIFT_INT_ARR[tool_index]
  local reg_offset_float=ON_TOOL_SHIFT_FLOAT_ARR[tool_index]
  enter_critical
  floatRegDummy=read_input_float_register(reg_offset_float+0)
  rg_Width_arr[tool_index]=floatRegDummy
  floatRegDummy=read_input_float_register(reg_offset_float+1)
  rg_Depth_arr[tool_index]=floatRegDummy
  floatRegDummy=read_input_float_register(reg_offset_float+2)
  rg_DepthRel_arr[tool_index]=floatRegDummy
  intRegDummy=read_input_integer_register(reg_offset_int+0)
  rg_device_id_arr[tool_index]=intRegDummy
  intRegDummy=read_input_integer_register(reg_offset_int+1)
  rg_product_code_arr[tool_index]=intRegDummy
  intRegDummy=read_input_integer_register(reg_offset_int+2)
  rg_Status_arr[tool_index]=intRegDummy
  boolRegDummy=read_input_boolean_register(reg_offset_bool+0)
  rg_Busy_arr[tool_index]=boolRegDummy
  boolRegDummy=read_input_boolean_register(reg_offset_bool+1)
  rg_Grip_detected_arr[tool_index]=boolRegDummy
  boolRegDummy=read_input_boolean_register(reg_offset_bool+2)
  rg_S1_pushed_arr[tool_index]=boolRegDummy
  boolRegDummy=read_input_boolean_register(reg_offset_bool+3)
  rg_S1_triggered_arr[tool_index]=boolRegDummy
  boolRegDummy=read_input_boolean_register(reg_offset_bool+4)
  rg_S2_pushed_arr[tool_index]=boolRegDummy
  boolRegDummy=read_input_boolean_register(reg_offset_bool+5)
  rg_S2_triggered_arr[tool_index]=boolRegDummy
  boolRegDummy=read_input_boolean_register(reg_offset_bool+6)
  rg_Safety_error_arr[tool_index]=boolRegDummy
  exit_critical
  end 
  thread rg_dataRead_thread():
  if ON_DEBUG_LOG:
  textmsg("Starting rg_dataRead thread")
  end 
  while rg_dataRead_running:
  sync()
  rg_Depth_prev_arr=rg_Depth_arr
  if(rg_index==ON_DI_DUAL):
  rg_dataRead_RTDE(ON_DI_PRIMARY)
  rg_dataRead_RTDE(ON_DI_SECONDARY)
  else:
  rg_dataRead_RTDE(rg_index)
  end 
  end 
  if ON_DEBUG_LOG:
  textmsg("Stopping rg_dataRead thread")
  end 
  end 
  
  #======    End of OnRobot RG Interface    ======#
  #======    OnRobot TCP Messages    ======#
  
  on_tcp_log_msg_default="OnRobot: Robot TCP Offset set to:"
  
  #======    End of OnRobot TCP Messages    ======#
  #======    OnRobot TCP    ======#
  
  on_tcp_offset_actual=ON_ZEROFRAME
  on_tcp_offset_primary=ON_ZEROFRAME
  on_tcp_static_primary=ON_ZEROFRAME
  on_tcp_dynamic_primary=ON_ZEROFRAME
  on_tcp_adapters=ON_ZEROFRAME
  on_tcp_qc_primary=ON_ZEROFRAME
  on_tcp_base_primary=ON_ZEROFRAME
  on_tcp_gripper_static_primary=ON_ZEROFRAME
  on_tcp_workpiece_primary=ON_ZEROFRAME
  on_tcp_gripper_dynamic_primary=ON_ZEROFRAME
  on_tcp_static_secondary=ON_ZEROFRAME
  on_tcp_workpiece_secondary=ON_ZEROFRAME
  def on_tcp_init_adapters():
  if ON_DEBUG_LOG:
  textmsg("TCP Init Adapters start..")
  end 
  enter_critical
  on_tcp_adapters=ON_ZEROFRAME
  local adapterCount=length(on_tcp_adapters_array)
  local i=0
  while(i<adapterCount):
  on_tcp_adapters=pose_trans(on_tcp_adapters,on_tcp_adapters_array[i])
  i=i+1
  end
  exit_critical
  if ON_DEBUG_LOG:
  textmsg("TCP Init Adapters end.")
  end 
  end 
  def on_tcp_update_primary():
  if ON_DEBUG_LOG:
  textmsg("TCP Update Primary start..")
  end 
  on_tcp_gripper_dynamic_primary=p[0.0, 0.0, 0.0, 0.0, 0.0, 0.0]
  enter_critical
  on_tcp_dynamic_primary=pose_trans(on_tcp_static_primary,on_tcp_gripper_dynamic_primary)
  on_tcp_offset_primary=pose_trans(on_tcp_dynamic_primary,on_tcp_workpiece_primary)
  exit_critical
  if ON_DEBUG_LOG:
  textmsg("TCP Update Primary end.")
  end 
  end 
  def on_tcp_init_primary():
  if ON_DEBUG_LOG:
  textmsg("TCP Init Primary start..")
  end 
  enter_critical
  on_tcp_base_primary=pose_trans(on_tcp_adapters,on_tcp_qc_primary)
  on_tcp_static_primary=pose_trans(on_tcp_base_primary,on_tcp_gripper_static_primary)
  exit_critical
  on_tcp_update_primary()
  if ON_DEBUG_LOG:
  textmsg("TCP Init Primary end.")
  end 
  end 
  def on_tcp_offset_set(TCP_offset):
  if ON_DEBUG_LOG:
  textmsg("TCP Offset set started!")
  end 
  on_tcp_offset_send(TCP_offset)
  if(on_follow_tcp):
  set_tcp(TCP_offset)
  end 
  on_robot_TCP_offset=TCP_offset
  if ON_DEBUG_LOG:
  textmsg("TCP Offset set to: ",on_robot_TCP_offset)
  end 
  end 
  def on_tcp_offset_forced_set_actual(isPrimary=True):
  if(not on_follow_tcp):
  
  local tcp_log_msg=on_tcp_log_msg_default
  
  textmsg(tcp_log_msg,on_tcp_offset_actual)
  set_tcp(on_tcp_offset_actual)
  end 
  end 
  def on_tcp_update(isPrimary=True):
  on_tcp_update_primary()
  
  on_tcp_set_actual_to(isPrimary)
  end 
  def on_tcp_set_actual_to(isPrimary=True):
  
  on_tcp_offset_actual=on_tcp_offset_primary
  if(on_follow_tcp):
  textmsg(on_tcp_log_msg_default,on_tcp_offset_actual)
  end 
  
  on_tcp_active_is_primary=isPrimary
  on_tcp_offset_set(on_tcp_offset_actual)
  end 
  def on_tcp_update_workpiece_primary(workpiece_offset):
  if ON_DEBUG_LOG:
  textmsg("TCP Update Tool Primary start..")
  end 
  on_tcp_workpiece_primary=workpiece_offset
  on_tcp_update_primary()
  if ON_DEBUG_LOG:
  textmsg("TCP Update Tool Primary end.")
  end 
  end 
  def on_tcp_workpiece_rpy_get(xyz=[0.0,0.0,0.0],rpy=[0.0,0.0,0.0]):
  local rotvec=rpy2rotvec(rpy)
  local workpiece_offset=p[xyz[0],xyz[1],xyz[2],rotvec[0],rotvec[1],rotvec[2]]
  return workpiece_offset
  end 
  
  def on_tcp_update_workpiece(workpiece_offset,tool_index=0):
  if ON_DEBUG_LOG:
  textmsg("TCP Update Tool start..")
  end 
  if(tool_index!=ON_DI_SECONDARY):
  on_tcp_update_workpiece_primary(workpiece_offset)
  local isPrimary=True
  
  end 
  on_tcp_set_actual_to(isPrimary)
  if ON_DEBUG_LOG:
  textmsg("TCP Update Tool end.")
  end 
  end 
  def on_get_tcp_for(tool_index):
  if tool_index==ON_DI_SECONDARY:
  local actual_tcp=on_tcp_static_secondary
  else:
  local actual_tcp=on_tcp_static_primary
  end 
  return actual_tcp
  end 
  def on_tcp_custom_unused():
  return ON_ZEROFRAME
  end 
  def on_tcp_update_custom():
  if ON_DEBUG_LOG:
  textmsg("TCP Update Custom start..")
  end 
  if(on_custom_tcp_enabled):
  on_tcp_custom_unused()
  on_tcp_custom_unused()
  on_tcp_custom_unused()
  on_tcp_custom_unused()
  
  end 
  if ON_DEBUG_LOG:
  textmsg("TCP Update Custom end.")
  end 
  end 
  
  #======    End of OnRobot TCP    ======#
  #======    OnRobot Payload Messages    ======#
  
  

  
  
  
  

  

  

  
  #======    End of OnRobot Eye Engine    ======#
  #======    OnRobot RG Engine Messages    ======#
  
  rg_error_title="OnRobot - RG error"
  rg_device_id_waiting="Waiting for valid OnRobot RG ID..."
  rg_device_id_timeout="Waiting for valid OnRobot RG ID timed out.<br>Program halted."
  rg_status_error_title="OnRobot - RG Status error"
  rg_status_error_missing="Communication problem with an RG gripper. Please check the device.<br>Program halted."
  rg_else_error="Unknown error code:"
  rg_status_error_s1_triggered_single="The S1 Safety Switch has been triggered.<br>Please restart the RG gripper."
  rg_status_error_s1_pushed_single="The S1 Safety Switch has been pushed."
  rg_status_error_s2_triggered_single="The S2 Safety Switch has been triggered.<br>Please restart the RG gripper."
  rg_status_error_s2_pushed_single="The S2 Safety Switch has been pushed."
  rg_status_error_safety_system_single="Safety System error occured.<br>Please restart the RG gripper."
  
  #======    End of OnRobot RG Engine Messages    ======#
  #======    OnRobot RG Engine    ======#
  
  rg_dataProcess_running=False
  RG_STATUS_IGNORE_SHIFT=4
  def rg_status_int_get(tool_index):
  local status_int=binary_list_to_integer([rg_S1_pushed_arr[tool_index],rg_S1_triggered_arr[tool_index],rg_S2_pushed_arr[tool_index],rg_S2_triggered_arr[tool_index],rg_Safety_error_arr[tool_index]])
  return status_int
  end 
  def rg_dataProcess_status_errors(rg_stop=False):
  enter_critical
  local tool_index=rg_index
  if(tool_index==ON_DI_DUAL):
  tool_index=ON_DI_SECONDARY
  rg_stop=on_error((rg_device_id_arr[tool_index]!=tool_index),rg_status_error_missing,rg_status_error_title,rg_stop)
  rg_stop=on_error((rg_product_code_arr[tool_index]==ON_DEVICE_ID_MISSING),rg_status_error_missing,rg_status_error_title,rg_stop)
  tool_index=ON_DI_PRIMARY
  end 
  rg_stop=on_error((rg_device_id_arr[tool_index]!=tool_index),rg_status_error_missing,rg_status_error_title,rg_stop)
  rg_stop=on_error((rg_product_code_arr[tool_index]==ON_DEVICE_ID_MISSING),rg_status_error_missing,rg_status_error_title,rg_stop)
  
  local switch_error_single=rg_status_int_get(tool_index)
  local status_error_single=floor(rg_Status_arr[tool_index]/RG_STATUS_IGNORE_SHIFT)
  if(status_error_single!=switch_error_single):
  on_warning(((status_error_single-switch_error_single)>0),str_cat(rg_else_error,rg_Status_arr[tool_index]),rg_status_error_title)
  end 
  if(switch_error_single!=0):
  rg_stop=on_error(rg_S1_pushed_arr[tool_index],rg_status_error_s1_pushed_single,rg_status_error_title,rg_stop)
  rg_stop=on_error(rg_S1_triggered_arr[tool_index],rg_status_error_s1_triggered_single,rg_status_error_title,rg_stop)
  rg_stop=on_error(rg_S2_pushed_arr[tool_index],rg_status_error_s2_pushed_single,rg_status_error_title,rg_stop)
  rg_stop=on_error(rg_S2_triggered_arr[tool_index],rg_status_error_s2_triggered_single,rg_status_error_title,rg_stop)
  rg_stop=on_error(rg_Safety_error_arr[tool_index],rg_status_error_safety_system_single,rg_status_error_title,rg_stop)
  end 
  
  exit_critical
  return rg_stop
  end 
  def rg_dataProcess():
  enter_critical
  local tool_index=rg_index
  if tool_index==ON_DI_DUAL:
  else:
  rg_Width=rg_Width_arr[tool_index]
  rg_Depth=rg_Depth_arr[tool_index]
  rg_DepthRel=rg_DepthRel_arr[tool_index]
  rg_Busy=rg_Busy_arr[tool_index]
  rg_Grip_detected=rg_Grip_detected_arr[tool_index]
  end 
  exit_critical
  end 
  thread rg_dataProcess_thread():
  if ON_DEBUG_LOG:
  textmsg("Starting rg_dataProcess thread")
  end 
  while rg_dataProcess_running:
  sync()
  local rg_stop=False
  rg_stop=rg_dataProcess_status_errors(rg_stop)
  if rg_stop:
  halt
  end 
  rg_dataProcess()
  end 
  if ON_DEBUG_LOG:
  textmsg("Stopping rg_dataProcess thread")
  end 
  end 
  def rg_index_get():
  return rg_index
  end 
  
  #======    End of OnRobot RG Engine    ======#
  rg_mounting_angle_arr[0] = 0.523599
  rg_fingertip_arr[0] = 4.599999904632568
  rg_Depth_arr[0] = 38.29999923706054
  textmsg(on_devices_primary_log, ": Eyes + Quick Changer + RG2 + [0.0, 0.0, 0.0, 0.0, 0.0, 0.0]")
  on_follow_tcp = False
  on_tcp_active_is_primary = True
  on_tcp_adapters_array = [p[0.0, 0.0, 0.012, 0.0, 0.0, 0.0]]
  on_mass_adapters_array = [0.282]
  on_tcp_qc_primary = p[0.0, 0.0, 0.0136, 0.0, 0.0, 0.0]
  on_cog_qc_primary = p[0.0, 0.0, 0.004, 0.0, 0.0, 0.0]
  on_mass_qc_primary = 0.06
  on_tcp_gripper_static_primary = rg_mount_tcp(rg_mounting_angle_arr[0])
  on_cog_gripper_primary = rg_mount_cog(rg_mounting_angle_arr[0])
  on_mass_gripper_primary = 0.78
  on_tcp_workpiece_primary = p[0.0, 0.0, 0.0, 0.0, 0.0, 0.0]
  on_cog_workpiece_primary = p[0.0, 0.0, 0.0, 0.0, 0.0, 0.0]
  on_mass_workpiece_primary = 0.0
  #======    OnRobot  Messages    ======#
  
  cb_io_index_out_of_range_message="Error trying to perform ComputeBox IO operation."
  cb_index_out_of_range_message_title="OnRobot - Index out of range"
  

  

  
  #======    End of OnRobot Eye EyeSendPose    ======#
  #======    OnRobot Eye EyePick Messages    ======#
  
  
  #======    End of OnRobot Eye EyePick Messages    ======#
  #======    OnRobot Eye EyeInspect    ======#
  
  def eyes_inspect(program_id,inspect_limit=0):
  return eyes_locate(program_id,inspect_limit)
  end
  def eyes_getworkpiecematch():
  local result=on_conn_xmlrpc.eye_get_workpiece_inspection_match_percentage()
  return result
  end 
  def eyes_getworkpieceeval():
  local result=on_conn_xmlrpc.eye_get_workpiece_inspection_eval()
  return result
  end 
  

  
 
  #======    End of OnRobot CB Run    ======#
  #======    OnRobot Eye Run    ======#
  
  sync()
  sync()
  sync()
  sync()
  sync()
  
  #======    End of OnRobot Eye Run    ======#
  #======    OnRobot RG Run    ======#
  
  def rg_wait_for_init(tool_index):
  local rg_timeout=0
  while not((rg_product_code_arr[tool_index]==RG_DEVICE_ID_RG2)or(rg_product_code_arr[tool_index]==RG_DEVICE_ID_RG6)):
  sync()
  rg_timeout=rg_timeout+1
  if(rg_timeout>ON_INIT_TIMEOUT):
  popup(rg_device_id_timeout,rg_error_title,error=True,blocking=False)
  halt
  end 
  end 
  done_waiting_for_init("RG",rg_product_code_arr[tool_index],tool_index)
  end 
  rg_dataRead_running=True
  sync()
  run rg_dataRead_thread()
  sync()
  textmsg(rg_device_id_waiting)
  if(rg_index==ON_DI_DUAL):
  rg_wait_for_init(ON_DI_PRIMARY)
  rg_wait_for_init(ON_DI_SECONDARY)
  else:
  rg_wait_for_init(rg_index)
  end 
  sync()
  rg_dataProcess_running=True
  sync()
  run rg_dataProcess_thread()
  sync()
  run rg_monitor_thread()
  sync()
  
  #======    End of OnRobot RG Run    ====== START#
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
  global Waypoint_3_p=p[-.206331968965, -.497838673522, -.064026522761, -2.613660637500, 1.335120535459, -.025721254140]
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
  run Thread_1()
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
      #   Type: Eyes Get Workpiece BLÃ…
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
        $ 8 "EyesWorkpCountâ‰”eyes_workp_cnt" "noBreak"
        global EyesWorkpCount=eyes_workp_cnt
        $ 9 "EyesWorkpPoseâ‰”eyes_workp_pose" "noBreak"
        global EyesWorkpPose=eyes_workp_pose
        $ 10 "EyesWorkpieceâ‰”eyes_workp_type" "noBreak"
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
      #   Type: Eyes Get Workpiece RÃ˜D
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
        $ 24 "EyesWorkpCountâ‰”eyes_workp_cnt" "noBreak"
        global EyesWorkpCount=eyes_workp_cnt
        $ 25 "EyesWorkpPoseâ‰”eyes_workp_pose" "noBreak"
        global EyesWorkpPose=eyes_workp_pose
        $ 26 "EyesWorkpieceâ‰”eyes_workp_type" "noBreak"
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
      #   Type: Eyes Get Workpiece GRÃ˜N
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
        $ 40 "EyesWorkpCountâ‰”eyes_workp_cnt" "noBreak"
        global EyesWorkpCount=eyes_workp_cnt
        $ 41 "EyesWorkpPoseâ‰”eyes_workp_pose" "noBreak"
        global EyesWorkpPose=eyes_workp_pose
        $ 42 "EyesWorkpieceâ‰”eyes_workp_type" "noBreak"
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
      #   Type: Eyes Get Workpiece GUL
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
        $ 56 "EyesWorkpCountâ‰”eyes_workp_cnt" "noBreak"
        global EyesWorkpCount=eyes_workp_cnt
        $ 57 "EyesWorkpPoseâ‰”eyes_workp_pose" "noBreak"
        global EyesWorkpPose=eyes_workp_pose
        $ 58 "EyesWorkpieceâ‰”eyes_workp_type" "noBreak"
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
