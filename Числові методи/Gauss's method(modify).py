matrix = [
    [1,0,1],
    [2,3,1],
    [1,-1,-1]
]
Bs = [0,1,2]
n = len(matrix)
roots = [0 for _ in range(n)]

origin_matrix = [matrix[i][:] for i in range(n)]
origin_Bs = Bs[:]

for k in range(n):
    max_index = k
    for i in range(k+1, n):
        if abs(matrix[i][k]) > abs(matrix[max_index][k]):
            max_index = i
    if max_index != k:
        matrix[k], matrix[max_index] = matrix[max_index], matrix[k]
        Bs[k], Bs[max_index] = Bs[max_index], Bs[k]

    diagonal_el = matrix[k][k]
    for j in range(k, n):
        matrix[k][j] /= diagonal_el
    Bs[k] /= diagonal_el

    for i in range(k+1, n):
        future_zero_el = matrix[i][k]
        for j in range(n):
            matrix[i][j] = matrix[i][j] - future_zero_el * matrix[k][j]
        Bs[i] = Bs[i] - future_zero_el * Bs[k]

for k in range(n-1, -1, -1):
    roots[k] = Bs[k] - sum(roots[j]*matrix[k][j] for j in range(k+1, n))
residual_vector = [origin_Bs[i] - sum(origin_matrix[i][j]*roots[j] for j in range(n)) for i in range(n)]
residual_norm = sum(residual_vector[i]**2 for i in range(n))**0.5

print("Корені: ", roots)
print("Вектор нев'язки: ", residual_vector)
print("Норма нев'язки: ", residual_norm)