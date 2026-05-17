def two_blocks(turning):
    if(turning == "LEFT"):
        agent.place(FORWARD)
        agent.move(LEFT, 1)
        agent.place(FORWARD)
        agent.move(LEFT, 1)
        agent.turn_right()
        agent.move(LEFT, 2)
    elif(turning == "RIGHT"):
        agent.move(LEFT, 1)
        agent.place(FORWARD)
        agent.move(LEFT, 1)
        agent.place(FORWARD)

def single_wall(turning):
    for i in range(4):
        agent.place(FORWARD)
        if(i < 3):
            agent.move(LEFT, 1)
    if(turning == "LEFT"):
        agent.turn_left()
    elif(turning == "RIGHT"):
        agent.move(LEFT, 2)
        agent.turn_right()

def cross_structure():
    for k in range(3):
        for i in range(3):
            for j in range(4):
                if(j == 3 and i == 2):
                    agent.place(FORWARD)
                    agent.turn_left()
                else:
                    agent.place(FORWARD)

                if(j != 3):
                    agent.move(LEFT, 1)
                
            if(i != 2):
                if(i == 0):
                    agent.move(LEFT, 1)
                    agent.place(FORWARD)
                agent.move(LEFT, 1)
                agent.turn_right()
                agent.move(LEFT, 2)
    
def one_level():
    two_blocks("LEFT")

    single_wall("LEFT")

    cross_structure()

    single_wall("RIGHT")

    two_blocks("RIGHT")

def ceiling():
    agent.move(FORWARD, 2)
    for i in range(8):
        for j in range(5):
            agent.place(DOWN)
            if(j != 4):
                agent.move(FORWARD, 1)
        if(i != 1 and i != 3 and i != 5 and i != 7):
            agent.turn_left()
            agent.move(FORWARD, 1)
            agent.place(DOWN)
            agent.turn_right()
            agent.move(FORWARD, 1)
            agent.turn_left()
        else:
            agent.turn_right()
            agent.move(FORWARD, 1)
            agent.place(DOWN)
            agent.move(FORWARD, 1)
            agent.turn_right()
    agent.move(RIGHT, 1)
    agent.move(FORWARD, 1)

    for k in range(2):
        for i in range(2):
            for j in range(5):
                agent.place(DOWN)
                if(j != 4):
                    agent.move(FORWARD, 1)
            if(i != 1):
                agent.turn_left()
                agent.move(FORWARD, 1)
                agent.place(DOWN)
                agent.turn_right()
                agent.move(FORWARD, 1)
                agent.turn_left()
        agent.move(BACK, 5)
        agent.move(RIGHT, 5)
        agent.turn_left()

    agent.move(FORWARD, 4)
    agent.move(RIGHT, 1)
    agent.place(DOWN)
    agent.move(LEFT, 1)
    agent.move(FORWARD, 1)
    agent.place(DOWN)
    agent.move(LEFT, 1)
    agent.move(FORWARD, 1)
    agent.place(DOWN)
    agent.move(BACK, 9)
    agent.move(RIGHT, 1)
    agent.move(DOWN, 1)
    agent.place(FORWARD)
    agent.move(DOWN, 1)
    agent.place(FORWARD)
    agent.set_slot(2)
    agent.move(DOWN, 1)
    agent.place(FORWARD)
    agent.move(DOWN, 1)
    agent.place(FORWARD)
    agent.move(DOWN, 2)
    

def fence():
    agent.move(BACK, 4)
    agent.set_slot(5)
    agent.place(FORWARD)
    agent.set_slot(4)

    for i in range(11):
        agent.move(LEFT, 1)
        agent.place(FORWARD)
    agent.move(LEFT, 1)
    agent.turn_right()
    agent.move(LEFT, 2)
    agent.place(FORWARD)
    
    for i in range(3):
        for j in range(21):
            agent.move(LEFT, 1)
            agent.place(FORWARD)
        agent.move(LEFT, 1)
        agent.turn_right()
        agent.move(LEFT, 2)
        agent.place(FORWARD)

    for i in range(8):
        agent.move(LEFT, 1)
        agent.place(FORWARD)
    agent.set_slot(6)
    agent.move(LEFT, 1)
    agent.place(FORWARD)
    agent.move(UP, 1)
    agent.place(FORWARD)
    agent.move(LEFT, 2)
    agent.place(FORWARD)
    agent.move(DOWN, 1)
    agent.destroy(FORWARD)
    agent.place(FORWARD)  
    agent.move(RIGHT, 1)
    agent.interact(FORWARD)
    agent.move(FORWARD, 4)
    agent.interact(FORWARD)
    agent.move(UP, 10)


def on_chat():
    agent.set_slot(1)
    agent.set_item(BAMBOO_PLANKS, 64, 1)
    agent.set_item(GLASS, 64, 2)
    agent.set_item(OAK_DOOR, 64, 3)
    agent.set_item(BAMBOO_FENCE, 64, 4)
    agent.set_item(BAMBOO_FENCE_GATE, 64, 5)
    agent.set_item(SEA_LANTERN, 64, 6)

    for i in range(6):
        if (i != 2 and i != 3):
            agent.set_slot(1)
        else:
            agent.set_slot(2)
        one_level()
        agent.move(UP, 1)
        agent.move(LEFT, 2)

    ceiling()

    agent.set_slot(3)
    agent.place(FORWARD)

    fence()
    

    

                

player.on_chat("casa", on_chat)