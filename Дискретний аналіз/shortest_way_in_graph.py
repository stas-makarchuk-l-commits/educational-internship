matrix = [
    [0,10,7,0,0,0,0,0,0],
    [10,0,0,3,10,0,0,0,0],
    [7,0,0,6,0,1,0,0,0],
    [0,3,6,0,2,0,2,0,0],
    [0,10,0,2,0,0,0,3,10],
    [0,0,1,0,0,0,5,0,0],
    [0,0,0,2,0,5,0,5,0],
    [0,0,0,0,3,0,5,0,5],
    [0,0,0,0,10,0,0,5,0]
]

min_weight = {0: 0}
for i in range(1, len(matrix)):
    min_weight[i] = float('inf')
parent = {0: None}
visited_apex = set()
current_apex = 0

while True:
    visited_apex.add(current_apex)
    weight_apex = min_weight[current_apex]

    for j in range(len(matrix)):
        if matrix[current_apex][j] != 0 and j not in visited_apex:
            weight_j = weight_apex + matrix[current_apex][j]
            if weight_j < min_weight[j]:
                min_weight[j] = weight_j
                parent[j] = current_apex


    unvisited_apex = [key for key in min_weight.keys() if key not in visited_apex]
    if not unvisited_apex:
        break
    current_apex = min(unvisited_apex, key = min_weight.get)

shortest_path = []
current_apex = len(matrix)-1
while current_apex is not None:
    shortest_path.append(current_apex)
    current_apex = parent[current_apex]
shortest_path.reverse()

print(f"Вага найкоротшого маршруту з вершини v1 до вершини v9:\t{min_weight[len(matrix)-1]}")
print("Маршрут мінімальної ваги з вершини v1 до вершини v9: ", end="")
print(*['v'+str(apex+1) for apex in shortest_path], sep=" -> ")