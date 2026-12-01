-- --------------------------------------------------------
-- Host:                         127.0.0.1
-- Versión del servidor:         13.0.2-MariaDB - MariaDB Server
-- SO del servidor:              Win64
-- HeidiSQL Versión:             12.20.0.7320
-- --------------------------------------------------------

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET NAMES utf8 */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;


-- Volcando estructura de base de datos para intercambio_libros
CREATE DATABASE IF NOT EXISTS `intercambio_libros` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci */;
USE `intercambio_libros`;

-- Volcando estructura para tabla intercambio_libros.administrador
CREATE TABLE IF NOT EXISTS `administrador` (
  `IdAdministrador` int(11) NOT NULL,
  `Nombre` varchar(60) NOT NULL,
  `Apellido` varchar(60) NOT NULL,
  `UsuarioAcceso` varchar(30) NOT NULL,
  `Contrasena` varchar(255) NOT NULL,
  `NivelAcceso` tinyint(4) NOT NULL,
  `FechaRegistro` datetime NOT NULL DEFAULT current_timestamp(),
  `EsActivo` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`IdAdministrador`),
  UNIQUE KEY `UQ_Administrador_Acceso` (`UsuarioAcceso`),
  CONSTRAINT `CK_Administrador_Id` CHECK (`IdAdministrador` >= 0),
  CONSTRAINT `CK_Administrador_Nombre` CHECK (char_length(trim(`Nombre`)) > 0),
  CONSTRAINT `CK_Administrador_Apell` CHECK (char_length(trim(`Apellido`)) > 0),
  CONSTRAINT `CK_Administrador_Acceso` CHECK (char_length(trim(`UsuarioAcceso`)) >= 4),
  CONSTRAINT `CK_Administrador_Contra` CHECK (char_length(`Contrasena`) >= 6),
  CONSTRAINT `CK_Administrador_Nivel` CHECK (`NivelAcceso` between 1 and 3)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla intercambio_libros.administrador: ~2 rows (aproximadamente)
INSERT INTO `administrador` (`IdAdministrador`, `Nombre`, `Apellido`, `UsuarioAcceso`, `Contrasena`, `NivelAcceso`, `FechaRegistro`, `EsActivo`) VALUES
	(1, 'Ariel', 'Villa', 'avilla', 'Admin2026', 3, '2026-11-10 18:31:18', 1),
	(2, 'Joule', 'Suñiga', 'jsuniga', 'Admin2026', 2, '2026-11-10 18:31:18', 1);

-- Volcando estructura para tabla intercambio_libros.autor
CREATE TABLE IF NOT EXISTS `autor` (
  `IdAutor` int(11) NOT NULL,
  `Nombre` varchar(60) NOT NULL,
  `Apellido` varchar(60) NOT NULL,
  `Nacionalidad` varchar(60) NOT NULL,
  `FechaNacimiento` date NOT NULL,
  `RutaImagen` varchar(260) NOT NULL DEFAULT '',
  `FechaRegistro` datetime NOT NULL DEFAULT current_timestamp(),
  `EsActivo` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`IdAutor`),
  CONSTRAINT `CK_Autor_Id` CHECK (`IdAutor` >= 0),
  CONSTRAINT `CK_Autor_Nombre` CHECK (char_length(trim(`Nombre`)) > 0),
  CONSTRAINT `CK_Autor_Apell` CHECK (char_length(trim(`Apellido`)) > 0),
  CONSTRAINT `CK_Autor_Nacion` CHECK (char_length(trim(`Nacionalidad`)) > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla intercambio_libros.autor: ~4 rows (aproximadamente)
INSERT INTO `autor` (`IdAutor`, `Nombre`, `Apellido`, `Nacionalidad`, `FechaNacimiento`, `RutaImagen`, `FechaRegistro`, `EsActivo`) VALUES
	(1, 'Gabriel', 'García Márquez', 'Colombiana', '1927-03-06', '', '2026-11-10 18:31:18', 1),
	(2, 'Julio', 'Cortázar', 'Argentina', '1914-08-26', '', '2026-11-10 18:31:18', 1),
	(3, 'Isabel', 'Allende', 'Chilena', '1942-08-02', '', '2026-11-10 18:31:18', 1),
	(74667297, 'Juan', 'Rulfo', 'Sin especificar', '1900-01-01', '', '2026-11-26 19:16:58', 1);

-- Volcando estructura para tabla intercambio_libros.categoria
CREATE TABLE IF NOT EXISTS `categoria` (
  `IdCategoria` int(11) NOT NULL,
  `Nombre` varchar(60) NOT NULL,
  `Descripcion` varchar(200) NOT NULL DEFAULT '',
  `RestringidaMenores` tinyint(1) NOT NULL DEFAULT 0,
  `FechaRegistro` datetime NOT NULL DEFAULT current_timestamp(),
  `EsActivo` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`IdCategoria`),
  CONSTRAINT `CK_Categoria_Id` CHECK (`IdCategoria` >= 0),
  CONSTRAINT `CK_Categoria_Nombre` CHECK (char_length(trim(`Nombre`)) > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla intercambio_libros.categoria: ~3 rows (aproximadamente)
INSERT INTO `categoria` (`IdCategoria`, `Nombre`, `Descripcion`, `RestringidaMenores`, `FechaRegistro`, `EsActivo`) VALUES
	(1, 'Novela', 'Narrativa de ficción de larga extensión', 0, '2026-11-10 18:31:18', 1),
	(2, 'Cuento', 'Narrativa breve', 0, '2026-11-10 18:31:18', 1),
	(3, 'Terror', 'Historias de miedo y suspenso', 1, '2026-11-10 18:31:18', 1);

-- Volcando estructura para tabla intercambio_libros.detalleprestamo
CREATE TABLE IF NOT EXISTS `detalleprestamo` (
  `IdPrestamo` int(11) NOT NULL,
  `IdEjemplar` int(11) NOT NULL,
  PRIMARY KEY (`IdPrestamo`,`IdEjemplar`),
  KEY `FK_DetallePrestamo_Ejemplar` (`IdEjemplar`),
  CONSTRAINT `FK_DetallePrestamo_Ejemplar` FOREIGN KEY (`IdEjemplar`) REFERENCES `ejemplar` (`IdEjemplar`),
  CONSTRAINT `FK_DetallePrestamo_Prestamo` FOREIGN KEY (`IdPrestamo`) REFERENCES `prestamo` (`IdPrestamo`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla intercambio_libros.detalleprestamo: ~3 rows (aproximadamente)
INSERT INTO `detalleprestamo` (`IdPrestamo`, `IdEjemplar`) VALUES
	(1, 1),
	(2, 2),
	(3, 3);

-- Volcando estructura para tabla intercambio_libros.detalles_pedidos
CREATE TABLE IF NOT EXISTS `detalles_pedidos` (
  `IdDetalle` int(11) NOT NULL AUTO_INCREMENT,
  `IdPedido` int(11) NOT NULL,
  `IdLibro` int(11) NOT NULL,
  `Condicion` varchar(10) NOT NULL DEFAULT '',
  `Cantidad` int(11) NOT NULL,
  `PrecioUnitario` decimal(10,2) NOT NULL,
  PRIMARY KEY (`IdDetalle`),
  KEY `FK_Detalles_Pedidos_Pedido` (`IdPedido`),
  KEY `FK_Detalles_Pedidos_Libro` (`IdLibro`),
  CONSTRAINT `FK_Detalles_Pedidos_Libro` FOREIGN KEY (`IdLibro`) REFERENCES `libro` (`IdLibro`),
  CONSTRAINT `FK_Detalles_Pedidos_Pedido` FOREIGN KEY (`IdPedido`) REFERENCES `pedidos` (`IdPedido`),
  CONSTRAINT `CK_Detalles_Pedidos_Cant` CHECK (`Cantidad` > 0),
  CONSTRAINT `CK_Detalles_Pedidos_Precio` CHECK (`PrecioUnitario` >= 0)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Volcando datos para la tabla intercambio_libros.detalles_pedidos: ~1 rows (aproximadamente)
INSERT INTO `detalles_pedidos` (`IdDetalle`, `IdPedido`, `IdLibro`, `Condicion`, `Cantidad`, `PrecioUnitario`) VALUES
	(1, 1, 1232, 'Bueno', 1, 102.00);

-- Volcando estructura para tabla intercambio_libros.editorial
CREATE TABLE IF NOT EXISTS `editorial` (
  `IdEditorial` int(11) NOT NULL,
  `Nombre` varchar(100) NOT NULL,
  `PaisOrigen` varchar(60) NOT NULL,
  `AnioFundacion` smallint(6) NOT NULL,
  `FechaRegistro` datetime NOT NULL DEFAULT current_timestamp(),
  `EsActivo` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`IdEditorial`),
  CONSTRAINT `CK_Editorial_Id` CHECK (`IdEditorial` >= 0),
  CONSTRAINT `CK_Editorial_Nombre` CHECK (char_length(trim(`Nombre`)) > 0),
  CONSTRAINT `CK_Editorial_Pais` CHECK (char_length(trim(`PaisOrigen`)) > 0),
  CONSTRAINT `CK_Editorial_Anio` CHECK (`AnioFundacion` >= 1400)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla intercambio_libros.editorial: ~3 rows (aproximadamente)
INSERT INTO `editorial` (`IdEditorial`, `Nombre`, `PaisOrigen`, `AnioFundacion`, `FechaRegistro`, `EsActivo`) VALUES
	(1, 'Sudamericana', 'Argentina', 1939, '2026-11-10 18:31:18', 1),
	(2, 'Planeta', 'España', 1949, '2026-11-10 18:31:18', 1),
	(64312942, 'patito', 'Sin especificar', 2026, '2026-11-26 18:58:55', 1);

-- Volcando estructura para tabla intercambio_libros.ejemplar
CREATE TABLE IF NOT EXISTS `ejemplar` (
  `IdEjemplar` int(11) NOT NULL,
  `IdLibro` int(11) NOT NULL,
  `CodigoInventario` varchar(12) NOT NULL,
  `Condicion` varchar(10) NOT NULL DEFAULT 'Nuevo',
  `Disponible` tinyint(1) NOT NULL DEFAULT 1,
  `FechaRegistro` datetime NOT NULL DEFAULT current_timestamp(),
  `EsActivo` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`IdEjemplar`),
  UNIQUE KEY `UQ_Ejemplar_Codigo` (`CodigoInventario`),
  KEY `FK_Ejemplar_Libro` (`IdLibro`),
  CONSTRAINT `FK_Ejemplar_Libro` FOREIGN KEY (`IdLibro`) REFERENCES `libro` (`IdLibro`),
  CONSTRAINT `CK_Ejemplar_Id` CHECK (`IdEjemplar` >= 0),
  CONSTRAINT `CK_Ejemplar_Codigo` CHECK (char_length(trim(`CodigoInventario`)) > 0),
  CONSTRAINT `CK_Ejemplar_Condicion` CHECK (`Condicion` in ('Nuevo','Bueno','Regular','Dañado'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla intercambio_libros.ejemplar: ~27 rows (aproximadamente)
INSERT INTO `ejemplar` (`IdEjemplar`, `IdLibro`, `CodigoInventario`, `Condicion`, `Disponible`, `FechaRegistro`, `EsActivo`) VALUES
	(1, 1, 'EJ-0001', 'Nuevo', 0, '2026-11-10 18:31:18', 1),
	(2, 1, 'EJ-0002', 'Bueno', 0, '2026-11-10 18:31:18', 1),
	(3, 2, 'EJ-0003', 'Regular', 0, '2026-11-10 18:31:18', 1),
	(4, 3, 'EJ-0004', 'Dañado', 0, '2026-11-10 18:31:18', 1),
	(12, 1232, 'LIB5-001', 'Bueno', 1, '2026-11-22 19:19:33', 0),
	(123, 1232, 'LIB5-002', 'Bueno', 0, '2026-11-22 19:19:54', 1),
	(1234, 1232, 'LIB5-003', 'Bueno', 1, '2026-11-22 19:20:04', 1),
	(1235, 12322, 'E1235', 'Nuevo', 0, '2026-11-25 17:33:06', 1),
	(1236, 12322, 'E1236', 'Nuevo', 1, '2026-11-25 17:33:06', 1),
	(1237, 1, 'E1237', 'Nuevo', 1, '2026-11-26 19:01:18', 1),
	(1238, 1, 'E1238', 'Nuevo', 1, '2026-11-26 19:01:18', 1),
	(1239, 1, 'E1239', 'Nuevo', 1, '2026-11-26 19:01:18', 1),
	(1240, 123, 'E1240', 'Nuevo', 1, '2026-11-26 19:01:48', 1),
	(1241, 123, 'E1241', 'Nuevo', 1, '2026-11-26 19:01:48', 1),
	(1242, 123, 'E1242', 'Nuevo', 1, '2026-11-26 19:01:48', 1),
	(1243, 1231, 'E1243', 'Nuevo', 1, '2026-11-26 19:02:13', 1),
	(1244, 1231, 'E1244', 'Nuevo', 1, '2026-11-26 19:02:13', 1),
	(1245, 1231, 'E1245', 'Nuevo', 1, '2026-11-26 19:02:13', 1),
	(1246, 1231, 'E1246', 'Nuevo', 1, '2026-11-26 19:02:13', 1),
	(1247, 1231, 'E1247', 'Nuevo', 1, '2026-11-26 19:02:13', 1),
	(1248, 2, 'E1248', 'Nuevo', 1, '2026-11-26 19:02:50', 1),
	(1249, 2, 'E1249', 'Nuevo', 1, '2026-11-26 19:02:50', 1),
	(1250, 2, 'E1250', 'Nuevo', 1, '2026-11-26 19:02:50', 1),
	(1251, 3, 'E1251', 'Nuevo', 1, '2026-11-26 19:03:09', 1),
	(1252, 3, 'E1252', 'Nuevo', 1, '2026-11-26 19:03:09', 1),
	(1253, 3, 'E1253', 'Nuevo', 1, '2026-11-26 19:03:09', 1),
	(1254, 3, 'E1254', 'Nuevo', 1, '2026-11-26 19:03:09', 1);

-- Volcando estructura para tabla intercambio_libros.historialprestamo
CREATE TABLE IF NOT EXISTS `historialprestamo` (
  `IdHistorial` int(11) NOT NULL AUTO_INCREMENT,
  `IdPrestamo` int(11) NOT NULL,
  `Accion` varchar(255) NOT NULL,
  `FechaHora` datetime NOT NULL DEFAULT current_timestamp(),
  PRIMARY KEY (`IdHistorial`),
  KEY `FK_HistorialPrestamo_Prestamo` (`IdPrestamo`),
  CONSTRAINT `FK_HistorialPrestamo_Prestamo` FOREIGN KEY (`IdPrestamo`) REFERENCES `prestamo` (`IdPrestamo`) ON DELETE CASCADE,
  CONSTRAINT `CK_HistorialPrestamo_Accion` CHECK (char_length(trim(`Accion`)) > 0)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla intercambio_libros.historialprestamo: ~2 rows (aproximadamente)
INSERT INTO `historialprestamo` (`IdHistorial`, `IdPrestamo`, `Accion`, `FechaHora`) VALUES
	(1, 1, 'Usuario:1|Ejemplar:1|Prestamo:2026-10-01|Limite:2026-10-08|Devuelto:False|Activo:True', '2026-11-10 18:31:18'),
	(2, 3, 'Usuario:1|Ejemplar:3|Prestamo:2026-10-06|Limite:2026-10-13|Devuelto:False|Activo:True', '2026-11-10 18:31:18');

-- Volcando estructura para tabla intercambio_libros.intercambio
CREATE TABLE IF NOT EXISTS `intercambio` (
  `IdIntercambio` int(11) NOT NULL,
  `IdUsuarioSolicitante` int(11) NOT NULL,
  `IdLibroSolicitado` int(11) NOT NULL,
  `IdLibroOfrecido` int(11) DEFAULT NULL,
  `FechaSolicitud` date NOT NULL,
  `FechaConclusion` date DEFAULT NULL,
  `Estatus` tinyint(4) NOT NULL DEFAULT 0,
  `PuntoEncuentro` varchar(200) NOT NULL DEFAULT '',
  `FechaRegistro` datetime NOT NULL DEFAULT current_timestamp(),
  `EsActivo` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`IdIntercambio`),
  KEY `FK_Intercambio_Usuario` (`IdUsuarioSolicitante`),
  KEY `FK_Intercambio_Solicitado` (`IdLibroSolicitado`),
  KEY `FK_Intercambio_Ofrecido` (`IdLibroOfrecido`),
  CONSTRAINT `FK_Intercambio_Ofrecido` FOREIGN KEY (`IdLibroOfrecido`) REFERENCES `libro` (`IdLibro`),
  CONSTRAINT `FK_Intercambio_Solicitado` FOREIGN KEY (`IdLibroSolicitado`) REFERENCES `libro` (`IdLibro`),
  CONSTRAINT `FK_Intercambio_Usuario` FOREIGN KEY (`IdUsuarioSolicitante`) REFERENCES `usuario` (`IdUsuario`),
  CONSTRAINT `CK_Intercambio_Id` CHECK (`IdIntercambio` >= 0),
  CONSTRAINT `CK_Intercambio_Estatus` CHECK (`Estatus` between 0 and 4),
  CONSTRAINT `CK_Intercambio_Libros` CHECK (`IdLibroOfrecido` is null or `IdLibroOfrecido` <> `IdLibroSolicitado`),
  CONSTRAINT `CK_Intercambio_Concluido` CHECK (`Estatus` = 2 and `FechaConclusion` is not null or `Estatus` <> 2 and `FechaConclusion` is null),
  CONSTRAINT `CK_Intercambio_Fechas` CHECK (`FechaConclusion` is null or `FechaConclusion` >= `FechaSolicitud`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla intercambio_libros.intercambio: ~2 rows (aproximadamente)
INSERT INTO `intercambio` (`IdIntercambio`, `IdUsuarioSolicitante`, `IdLibroSolicitado`, `IdLibroOfrecido`, `FechaSolicitud`, `FechaConclusion`, `Estatus`, `PuntoEncuentro`, `FechaRegistro`, `EsActivo`) VALUES
	(1, 2, 3, 2, '2026-11-10', NULL, 0, 'Biblioteca central, mostrador', '2026-11-10 18:31:18', 1),
	(49822459, 7, 1232, 123, '2026-11-26', '2026-11-26', 2, 'En el Cinecut', '2026-11-26 17:20:33', 1);

-- Volcando estructura para tabla intercambio_libros.libro
CREATE TABLE IF NOT EXISTS `libro` (
  `IdLibro` int(11) NOT NULL,
  `Titulo` varchar(200) NOT NULL,
  `Isbn` varchar(13) NOT NULL,
  `IdAutor` int(11) NOT NULL,
  `IdCategoria` int(11) NOT NULL,
  `IdEditorial` int(11) NOT NULL,
  `AnioPublicacion` smallint(6) NOT NULL,
  `PuntoEntrega` varchar(100) NOT NULL DEFAULT '',
  `Precio` decimal(10,2) NOT NULL DEFAULT 0.00,
  `IdPropietario` int(11) DEFAULT NULL,
  `RutaImagen` varchar(260) NOT NULL DEFAULT '',
  `FechaRegistro` datetime NOT NULL DEFAULT current_timestamp(),
  `EsActivo` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`IdLibro`),
  UNIQUE KEY `UQ_Libro_Isbn` (`Isbn`),
  KEY `FK_Libro_Autor` (`IdAutor`),
  KEY `FK_Libro_Categoria` (`IdCategoria`),
  KEY `FK_Libro_Editorial` (`IdEditorial`),
  CONSTRAINT `FK_Libro_Autor` FOREIGN KEY (`IdAutor`) REFERENCES `autor` (`IdAutor`),
  CONSTRAINT `FK_Libro_Categoria` FOREIGN KEY (`IdCategoria`) REFERENCES `categoria` (`IdCategoria`),
  CONSTRAINT `FK_Libro_Editorial` FOREIGN KEY (`IdEditorial`) REFERENCES `editorial` (`IdEditorial`),
  CONSTRAINT `CK_Libro_Id` CHECK (`IdLibro` >= 0),
  CONSTRAINT `CK_Libro_Titulo` CHECK (char_length(trim(`Titulo`)) > 0),
  CONSTRAINT `CK_Libro_Isbn` CHECK (char_length(`Isbn`) in (10,13)),
  CONSTRAINT `CK_Libro_Anio` CHECK (`AnioPublicacion` >= 1400)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla intercambio_libros.libro: ~7 rows (aproximadamente)
INSERT INTO `libro` (`IdLibro`, `Titulo`, `Isbn`, `IdAutor`, `IdCategoria`, `IdEditorial`, `AnioPublicacion`, `PuntoEntrega`, `Precio`, `IdPropietario`, `RutaImagen`, `FechaRegistro`, `EsActivo`) VALUES
	(1, 'Cien años de soledad', '9780307474728', 1, 1, 1, 1967, 'Biblioteca central', 150.00, NULL, '', '2026-11-10 18:31:18', 1),
	(2, 'Rayuela', '9788437604572', 2, 1, 1, 1963, 'Cafetería del campus', 180.00, NULL, '', '2026-11-10 18:31:18', 1),
	(3, 'La casa de los espíritus', '9780553383805', 3, 1, 2, 1982, 'Biblioteca central', 210.00, NULL, '', '2026-11-10 18:31:18', 1),
	(123, 'Pedro Páramo', '9786070934', 1, 1, 2, 1984, '', 150.00, 7, 'ImagenesDatos\\Libro_123_4b117247.jpg', '2026-11-26 16:52:12', 1),
	(1231, 'el tiempo y la luz', '2111131222222', 3, 1, 1, 1999, '', 300.00, NULL, 'ImagenesDatos\\Libro_1231_8ce5bc9a.png', '2026-11-22 02:54:03', 1),
	(1232, 'El Principito', '2312431226', 3, 2, 1, 2021, '', 120.00, NULL, 'ImagenesDatos\\Libro_1232_54ddbfb9.jpg', '2026-11-22 19:16:56', 1),
	(12322, 'La divina comedia', '2132111231', 2, 1, 2, 1999, '', 0.00, NULL, 'ImagenesDatos\\Libro_12322_f2dbac7c.jpeg', '2026-11-22 23:11:13', 1);

-- Volcando estructura para tabla intercambio_libros.pago
CREATE TABLE IF NOT EXISTS `pago` (
  `IdPago` int(11) NOT NULL,
  `IdSancion` int(11) NOT NULL,
  `Monto` decimal(10,2) NOT NULL,
  `FechaPago` datetime NOT NULL DEFAULT current_timestamp(),
  `MetodoPago` varchar(15) NOT NULL DEFAULT 'Efectivo',
  `FechaRegistro` datetime NOT NULL DEFAULT current_timestamp(),
  `EsActivo` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`IdPago`),
  KEY `FK_Pago_Sancion` (`IdSancion`),
  CONSTRAINT `FK_Pago_Sancion` FOREIGN KEY (`IdSancion`) REFERENCES `sancion` (`IdSancion`),
  CONSTRAINT `CK_Pago_Id` CHECK (`IdPago` >= 0),
  CONSTRAINT `CK_Pago_Monto` CHECK (`Monto` > 0),
  CONSTRAINT `CK_Pago_Metodo` CHECK (`MetodoPago` in ('Efectivo','Tarjeta','Transferencia'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla intercambio_libros.pago: ~1 rows (aproximadamente)
INSERT INTO `pago` (`IdPago`, `IdSancion`, `Monto`, `FechaPago`, `MetodoPago`, `FechaRegistro`, `EsActivo`) VALUES
	(1, 1, 30.00, '2026-11-10 18:31:18', 'Efectivo', '2026-11-10 18:31:18', 1);

-- Volcando estructura para tabla intercambio_libros.pedidos
CREATE TABLE IF NOT EXISTS `pedidos` (
  `IdPedido` int(11) NOT NULL AUTO_INCREMENT,
  `Fecha` datetime NOT NULL DEFAULT current_timestamp(),
  `IdUsuario` int(11) DEFAULT NULL,
  `Cliente` varchar(121) NOT NULL,
  `Total` decimal(12,2) NOT NULL,
  PRIMARY KEY (`IdPedido`),
  KEY `FK_Pedidos_Usuario` (`IdUsuario`),
  CONSTRAINT `FK_Pedidos_Usuario` FOREIGN KEY (`IdUsuario`) REFERENCES `usuario` (`IdUsuario`),
  CONSTRAINT `CK_Pedidos_Cliente` CHECK (char_length(trim(`Cliente`)) > 0),
  CONSTRAINT `CK_Pedidos_Total` CHECK (`Total` >= 0)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Volcando datos para la tabla intercambio_libros.pedidos: ~1 rows (aproximadamente)
INSERT INTO `pedidos` (`IdPedido`, `Fecha`, `IdUsuario`, `Cliente`, `Total`) VALUES
	(1, '2026-11-25 18:16:57', 3, 'Administrador Sistema', 102.00);

-- Volcando estructura para tabla intercambio_libros.prestamo
CREATE TABLE IF NOT EXISTS `prestamo` (
  `IdPrestamo` int(11) NOT NULL,
  `IdUsuario` int(11) NOT NULL,
  `IdEjemplar` int(11) NOT NULL,
  `FechaPrestamo` date NOT NULL,
  `FechaLimite` date NOT NULL,
  `FechaDevolucionReal` date DEFAULT NULL,
  `Devuelto` tinyint(1) NOT NULL DEFAULT 0,
  `FechaRegistro` datetime NOT NULL DEFAULT current_timestamp(),
  `EsActivo` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`IdPrestamo`),
  KEY `FK_Prestamo_Usuario` (`IdUsuario`),
  KEY `FK_Prestamo_Ejemplar` (`IdEjemplar`),
  CONSTRAINT `FK_Prestamo_Ejemplar` FOREIGN KEY (`IdEjemplar`) REFERENCES `ejemplar` (`IdEjemplar`),
  CONSTRAINT `FK_Prestamo_Usuario` FOREIGN KEY (`IdUsuario`) REFERENCES `usuario` (`IdUsuario`),
  CONSTRAINT `CK_Prestamo_Id` CHECK (`IdPrestamo` >= 0),
  CONSTRAINT `CK_Prestamo_Limite` CHECK (`FechaLimite` >= `FechaPrestamo`),
  CONSTRAINT `CK_Prestamo_Devol` CHECK (`FechaDevolucionReal` is null or `FechaDevolucionReal` >= `FechaPrestamo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla intercambio_libros.prestamo: ~7 rows (aproximadamente)
INSERT INTO `prestamo` (`IdPrestamo`, `IdUsuario`, `IdEjemplar`, `FechaPrestamo`, `FechaLimite`, `FechaDevolucionReal`, `Devuelto`, `FechaRegistro`, `EsActivo`) VALUES
	(1, 1, 1, '2026-10-11', '2026-10-18', '2026-10-21', 1, '2026-11-10 18:31:18', 1),
	(2, 2, 2, '2026-11-05', '2026-11-12', NULL, 0, '2026-11-10 18:31:18', 1),
	(3, 1, 3, '2026-10-16', '2026-10-23', NULL, 0, '2026-11-10 18:31:18', 1),
	(4, 6, 1, '2026-11-21', '2026-11-28', NULL, 0, '2026-11-21 02:01:10', 1),
	(5, 6, 4, '2026-11-21', '2026-11-28', NULL, 0, '2026-11-21 02:02:05', 1),
	(6, 7, 123, '2026-11-26', '2026-12-03', NULL, 0, '2026-11-26 18:22:33', 1),
	(7, 7, 1235, '2026-11-26', '2026-12-03', NULL, 0, '2026-11-26 18:59:12', 1);

-- Volcando estructura para tabla intercambio_libros.sancion
CREATE TABLE IF NOT EXISTS `sancion` (
  `IdSancion` int(11) NOT NULL,
  `IdUsuario` int(11) NOT NULL,
  `IdPrestamo` int(11) NOT NULL,
  `Motivo` varchar(200) NOT NULL,
  `DiasRetraso` int(11) NOT NULL,
  `PorcentajePenalizacionCondicion` decimal(3,2) NOT NULL DEFAULT 0.00,
  `Monto` decimal(10,2) GENERATED ALWAYS AS (round(`DiasRetraso` * 10 + if(`DiasRetraso` > 0,`DiasRetraso` * 10,10) * `PorcentajePenalizacionCondicion`,2)) STORED,
  `FechaInicio` datetime NOT NULL DEFAULT current_timestamp(),
  `FechaFinDesactivacion` datetime NOT NULL,
  `Pagada` tinyint(1) NOT NULL DEFAULT 0,
  `FechaRegistro` datetime NOT NULL DEFAULT current_timestamp(),
  `EsActivo` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`IdSancion`),
  KEY `FK_Sancion_Usuario` (`IdUsuario`),
  KEY `FK_Sancion_Prestamo` (`IdPrestamo`),
  CONSTRAINT `FK_Sancion_Prestamo` FOREIGN KEY (`IdPrestamo`) REFERENCES `prestamo` (`IdPrestamo`),
  CONSTRAINT `FK_Sancion_Usuario` FOREIGN KEY (`IdUsuario`) REFERENCES `usuario` (`IdUsuario`),
  CONSTRAINT `CK_Sancion_Id` CHECK (`IdSancion` >= 0),
  CONSTRAINT `CK_Sancion_Motivo` CHECK (char_length(trim(`Motivo`)) > 0),
  CONSTRAINT `CK_Sancion_Dias` CHECK (`DiasRetraso` >= 0),
  CONSTRAINT `CK_Sancion_Porcent` CHECK (`PorcentajePenalizacionCondicion` between 0 and 1),
  CONSTRAINT `CK_Sancion_Fechas` CHECK (`FechaFinDesactivacion` >= `FechaInicio`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla intercambio_libros.sancion: ~1 rows (aproximadamente)
INSERT INTO `sancion` (`IdSancion`, `IdUsuario`, `IdPrestamo`, `Motivo`, `DiasRetraso`, `PorcentajePenalizacionCondicion`, `FechaInicio`, `FechaFinDesactivacion`, `Pagada`, `FechaRegistro`, `EsActivo`) VALUES
	(1, 1, 1, 'Devolución tardía', 3, 0.00, '2026-11-10 18:31:18', '2026-11-25 18:31:18', 1, '2026-11-10 18:31:18', 1);

-- Volcando estructura para tabla intercambio_libros.usuario
CREATE TABLE IF NOT EXISTS `usuario` (
  `IdUsuario` int(11) NOT NULL,
  `Nombre` varchar(60) NOT NULL,
  `Apellido` varchar(60) NOT NULL,
  `Email` varchar(100) NOT NULL,
  `Telefono` char(10) NOT NULL,
  `IdUniversitario` varchar(20) NOT NULL,
  `ContadorSanciones` int(11) NOT NULL DEFAULT 0,
  `EstaBaneado` tinyint(1) NOT NULL DEFAULT 0,
  `MotivoBaneo` varchar(200) NOT NULL DEFAULT '',
  `Rol` tinyint(4) NOT NULL DEFAULT 0,
  `ContrasenaHash` varchar(255) NOT NULL DEFAULT '',
  `RutaImagen` varchar(260) NOT NULL DEFAULT '',
  `FechaRegistro` datetime NOT NULL DEFAULT current_timestamp(),
  `EsActivo` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`IdUsuario`),
  UNIQUE KEY `UQ_Usuario_Email` (`Email`),
  UNIQUE KEY `UQ_Usuario_IdUniv` (`IdUniversitario`),
  CONSTRAINT `CK_Usuario_Id` CHECK (`IdUsuario` >= 0),
  CONSTRAINT `CK_Usuario_Nombre` CHECK (char_length(trim(`Nombre`)) > 0),
  CONSTRAINT `CK_Usuario_Apell` CHECK (char_length(trim(`Apellido`)) > 0),
  CONSTRAINT `CK_Usuario_Email` CHECK (`Email` like '%@%.%'),
  CONSTRAINT `CK_Usuario_Telefono` CHECK (`Telefono` regexp '^[0-9]{10}$'),
  CONSTRAINT `CK_Usuario_IdUniv` CHECK (char_length(trim(`IdUniversitario`)) > 0),
  CONSTRAINT `CK_Usuario_Contador` CHECK (`ContadorSanciones` >= 0),
  CONSTRAINT `CK_Usuario_Rol` CHECK (`Rol` in (0,1))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla intercambio_libros.usuario: ~7 rows (aproximadamente)
INSERT INTO `usuario` (`IdUsuario`, `Nombre`, `Apellido`, `Email`, `Telefono`, `IdUniversitario`, `ContadorSanciones`, `EstaBaneado`, `MotivoBaneo`, `Rol`, `ContrasenaHash`, `RutaImagen`, `FechaRegistro`, `EsActivo`) VALUES
	(1, 'María', 'López', 'maria.lopez@alumnos.udg.mx', '3312345678', '219876543', 1, 0, '', 0, '', '', '2026-11-10 18:31:18', 1),
	(2, 'Carlos', 'Ramírez', 'carlos.ramirez@alumnos.udg.mx', '3398765432', '218765432', 0, 0, '', 0, '', '', '2026-11-10 18:31:18', 1),
	(3, 'Administrador', 'Sistema', 'admin@gmail.com', '3300000000', 'ADMIN', 0, 0, '', 1, '100000.FImNwP1g3kzdsz4xBMWrgg==.HeRmnOwNVgkHwBmijQ+FLGuM4w3bZYk60TR8yCoQaxs=', '', '2026-11-10 18:33:57', 1),
	(4, 'Joule', 'Maciel', 'juan@gmail.com', '2222222222', '22222222', 0, 0, '', 0, '100000.Bk/vWUxCajautZNfn9NVjQ==.am0axCeMyowl4sImJy0d4axpN/J10Ff49oKfbcHdrkw=', '', '2026-11-16 23:35:27', 1),
	(5, 'joule', 'Maciel', 'Paco@gmail.com', '2222222222', '333333333', 0, 0, '', 0, '100000.3Pv+79CsmWwDfMhji5ByPg==.qxv+cbhcwU3AdzwwA7G0AURSjJrnyQwZCI0eT26vBdk=', '', '2026-11-17 11:34:52', 1),
	(6, 'Paco', 'Villa', 'pacos@gmail.com', '8888888888', '999999999', 0, 0, '', 0, '100000.IoOKsJnHgRHYrWMxL5xqtg==.20TOf9rOmvE4jlrOBX4XqRg0nSUpVn2x3JqnDy1h2c8=', 'ImagenesDatos\\usuario_6.png', '2026-11-21 02:00:27', 1),
	(7, 'Joule', 'Maciel', 'yulcito@gmail.com', '3326857153', '325022351', 0, 0, '', 0, '100000.l6m96d2FTMexA7yOA/kwlw==.qGyFnjLSsPxMonUs45Yw0AhLAD7OXyUehyQPruXRVjY=', '', '2026-11-25 00:17:15', 1);

-- Volcando estructura para vista intercambio_libros.vw_prestamosconretraso
-- Creando tabla temporal para superar errores de dependencia de VIEW
CREATE TABLE `vw_prestamosconretraso` (
	`IdPrestamo` INT(11) NOT NULL,
	`IdUsuario` INT(11) NOT NULL,
	`Usuario` VARCHAR(1) NOT NULL COLLATE 'utf8mb4_uca1400_ai_ci',
	`IdEjemplar` INT(11) NOT NULL,
	`FechaLimite` DATE NOT NULL,
	`FechaDevolucionReal` DATE NULL,
	`DiasRetraso` INT(8) NULL
);

-- Volcando estructura para vista intercambio_libros.vw_saldosanciones
-- Creando tabla temporal para superar errores de dependencia de VIEW
CREATE TABLE `vw_saldosanciones` (
	`IdSancion` INT(11) NOT NULL,
	`IdUsuario` INT(11) NOT NULL,
	`Usuario` VARCHAR(1) NOT NULL COLLATE 'utf8mb4_uca1400_ai_ci',
	`Monto` DECIMAL(10,2) NULL,
	`TotalPagado` DECIMAL(32,2) NOT NULL,
	`Saldo` DECIMAL(33,2) NULL,
	`Pagada` TINYINT(1) NOT NULL
);

-- Eliminando tabla temporal y crear estructura final de VIEW
DROP TABLE IF EXISTS `vw_prestamosconretraso`;
CREATE ALGORITHM=UNDEFINED SQL SECURITY DEFINER VIEW `vw_prestamosconretraso` AS SELECT  P.IdPrestamo,
        P.IdUsuario,
        CONCAT(U.Nombre, ' ', U.Apellido) AS Usuario,
        P.IdEjemplar,
        P.FechaLimite,
        P.FechaDevolucionReal,
        DATEDIFF(IFNULL(P.FechaDevolucionReal, CURDATE()), P.FechaLimite) AS DiasRetraso
FROM    Prestamo AS P
JOIN    Usuario  AS U ON U.IdUsuario = P.IdUsuario
WHERE   DATEDIFF(IFNULL(P.FechaDevolucionReal, CURDATE()), P.FechaLimite) > 0 
;

-- Eliminando tabla temporal y crear estructura final de VIEW
DROP TABLE IF EXISTS `vw_saldosanciones`;
CREATE ALGORITHM=UNDEFINED SQL SECURITY DEFINER VIEW `vw_saldosanciones` AS SELECT  S.IdSancion,
        S.IdUsuario,
        CONCAT(U.Nombre, ' ', U.Apellido) AS Usuario,
        S.Monto,
        IFNULL(PG.TotalPagado, 0)           AS TotalPagado,
        S.Monto - IFNULL(PG.TotalPagado, 0) AS Saldo,
        S.Pagada
FROM    Sancion AS S
JOIN    Usuario AS U ON U.IdUsuario = S.IdUsuario
LEFT JOIN (SELECT IdSancion, SUM(Monto) AS TotalPagado
           FROM   Pago
           GROUP BY IdSancion) AS PG ON PG.IdSancion = S.IdSancion 
;

/*!40103 SET TIME_ZONE=IFNULL(@OLD_TIME_ZONE, 'system') */;
/*!40101 SET SQL_MODE=IFNULL(@OLD_SQL_MODE, '') */;
/*!40014 SET FOREIGN_KEY_CHECKS=IFNULL(@OLD_FOREIGN_KEY_CHECKS, 1) */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40111 SET SQL_NOTES=IFNULL(@OLD_SQL_NOTES, 1) */;
