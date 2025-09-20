import math

nota = int(input("Ingrese una nota (0-20): "))

if nota < 0 or nota > 20:
    print("Error: La nota debe estar entre 0 y 20.")
else:
    match nota:
        case n if 0 <= n <= 10:
            clasificacion = "Desaprobado"
        case n if 11 <= n <= 13:
            clasificacion = "Regular"
        case n if 14 <= n <= 17:
            clasificacion = "Bueno"
        case n if 18 <= n <= 20:
            clasificacion = "Excelente"

    print("Clasificación:", clasificacion)

    if nota >= 14 and nota % 2 == 0:
        print("Buen desempeño con nota par")

    if nota % 2 != 0 or nota < 11:
        print("Necesita reforzar")

    raiz = math.sqrt(nota)
    cubo = math.pow(nota, 3)

    print(f"Raíz cuadrada de la nota: {raiz:.1f}")
    print(f"Nota al cubo: {cubo}")

