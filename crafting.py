# crafting pattern
wood_planks = '''
OO
OB
'''

crafting_bench = '''
BB
BB
'''

sticks = '''
OOO
OBO
OBO
'''

axe = '''
BBO
BBO
OBO
'''
pickaxe = '''
BBB
OBO
OBO
'''
shovel = '''
OBO
OBO
OBO
'''

door = '''
BBO
BBO
BBO
'''
torches = '''
OOO
OBO
OBO
'''
furnace = '''
BBB
BOB
BBB
'''
# add additional code below

api_url = 'minecraft://agent.ai/'
api_endpoint = 'crafting'
api_key = 'MC-KEY-821-597'
training_data = {
    'crafting': wood_planks
}
training_data = {
    'crafting': crafting_bench,
    'crafting2': sticks
}
ai.make_api_request(api_url, api_key, api_endpoint, training_data)


