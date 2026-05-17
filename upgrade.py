# connection variables
api_url = 'minecraft://agent.ai/'
api_endpoint = 'upgrade'
api_key = 'MC-KEY-821-597'
# training data
training_data = {
    'axe': 'cobblestone',
    'pickaxe': 'cobblestone',
    'shovel' : 'cobblestone'
}
# API request
ai.make_api_request(
    api_url,
    api_key,
    api_endpoint,
    training_data
)