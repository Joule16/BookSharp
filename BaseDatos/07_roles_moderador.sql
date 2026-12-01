SET NAMES utf8mb4;

USE Intercambio_libros;

ALTER TABLE Usuario DROP CONSTRAINT IF EXISTS CK_Usuario_Rol;

ALTER TABLE Usuario
    ADD CONSTRAINT CK_Usuario_Rol CHECK (Rol IN (0, 1, 2));
