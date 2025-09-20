precio = float(input("Ingrese el precio del producto: "))

codigo = int(input("Ingrese el código de descuento (1=Estudiante, 2=Empleado, 3=Cliente frecuente): "))

descuento = 0


match codigo:
    case 1:
        descuento = 0.10  
    case 2:
        descuento = 0.15  
    case 3:
        descuento = 0.20  
    case _:
        print("Código inválido, no se aplicará descuento.")
        descuento = 0


precio_final = precio - (precio * descuento)


if precio > 500:
    precio_final = precio_final - (precio_final * 0.05)  


print(f"El precio final es: {precio_final:.2f}")

