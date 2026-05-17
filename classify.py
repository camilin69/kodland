# connection variables
api_url = 'minecraft://agent.ai/'
api_endpoint = 'classify'
api_key = 'MC-KEY-821-597'
# training data
training_data = {
    'building_materials': 'cobblestone',
    'building_materials2': 'wood',
    'ore': 'coal_ore'
}
# API request
ai.make_api_request(
    api_url,
    api_key,
    api_endpoint,
    training_data
)