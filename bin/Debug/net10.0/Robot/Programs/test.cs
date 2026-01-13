def gripper_example():
    global RPC = rpc_factory("xmlrpc", "http://localhost:41414")
    # Remote procedure call object for the OnRobot gripper.
    # Using RPC, we can call functions inside the gripper's control system.

    global TOOL_INDEX = 0
    # One robot can have many grippers. We have only 1.
    # This constant needed by OnRobot RPC functions.

    def rg_is_busy():
        return RPC.rg_get_busy(TOOL_INDEX)
    end

    # width: [0, 110]
    # force: [0, 40]
    def rg_grip(width, force = 10):
        RPC.rg_grip(TOOL_INDEX, width + .0, force + .0)
        # + .0 required, because rg_grip expects float

        sleep(0.01) # Wait for the gripper to start moving before checking rg_is_busy()
        while (rg_is_busy()):
        end
    end

    p1 = p[.3, -.3, .1, 0, -3.1415, 0]
    p2 = p[.2, -.3, .1, 0, -3.1415, 0]
    times = 0
    while (times < 1):
        movej(get_inverse_kin(p1))
        movej(get_inverse_kin(p2))
        times = times + 1
    end

    rg_grip(0)
    rg_grip(50)
    rg_grip(0)
end
