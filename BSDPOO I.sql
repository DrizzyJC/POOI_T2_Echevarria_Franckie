
CREATE PROCEDURE sp_ListarPedidosPorAnio
    @Anio INT
AS
BEGIN
    SELECT 
        id,
        fechaPedido,
        apellidos,
        nombres,
        direccion,
        ciudadDestino
    FROM TablaPedidos
    WHERE YEAR(fechaPedido) = @Anio
END

INSERT INTO TablaPedidos
(fechaPedido, apellidos, nombres, direccion, ciudadDestino)
VALUES
('2023-03-15', 'Gomez', 'Ana', 'Jr. Arequipa 456', 'Arequipa'),
('2024-01-20', 'Lopez', 'Carlos', 'Av. Grau 789', 'Lima'),
('2024-07-05', 'Ramos', 'Lucia', 'Av. Brasil 321', 'Piura');


