-- --------------------------------------------------------
-- Host:                         127.0.0.1
-- Versión del servidor:         10.4.19-MariaDB - mariadb.org binary distribution
-- SO del servidor:              Win64
-- HeidiSQL Versión:             11.2.0.6213
-- --------------------------------------------------------

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET NAMES utf8 */;
/*!50503 SET NAMES utf8mb4 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;


-- Volcando estructura de base de datos para base_de_datos_de_ventas
CREATE DATABASE IF NOT EXISTS `base_de_datos_de_ventas` /*!40100 DEFAULT CHARACTER SET utf8mb4 */;
USE `base_de_datos_de_ventas`;

-- Volcando estructura para tabla base_de_datos_de_ventas.clientes
CREATE TABLE IF NOT EXISTS `clientes` (
  `ID_Cliente` int(11) NOT NULL,
  `Cliente` varchar(50) NOT NULL,
  `Telefono` varchar(50) NOT NULL,
  `Correo` varchar(50) NOT NULL,
  PRIMARY KEY (`ID_Cliente`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Volcando datos para la tabla base_de_datos_de_ventas.clientes: ~4 rows (aproximadamente)
/*!40000 ALTER TABLE `clientes` DISABLE KEYS */;
INSERT INTO `clientes` (`ID_Cliente`, `Cliente`, `Telefono`, `Correo`) VALUES
	(1, 'Majo', '1138670818', 'Moncada200754@gmail.com'),
	(2, 'Esteban Vera', '11567145921', 'estebanverabelizan@gmail.com'),
	(3, 'Yaneth', '1125071415', 'semaya121@gmail.com'),
	(4, 'Daniel', '1159364806', 'Jodaheti1976@gmail.com');
/*!40000 ALTER TABLE `clientes` ENABLE KEYS */;

-- Volcando estructura para tabla base_de_datos_de_ventas.productos
CREATE TABLE IF NOT EXISTS `productos` (
  `ID_Producto` int(11) NOT NULL,
  `Nombre` varchar(50) NOT NULL DEFAULT '',
  `Precio` int(11) NOT NULL DEFAULT 0,
  `Categoria` varchar(50) NOT NULL DEFAULT '0',
  `Stock` int(11) NOT NULL,
  PRIMARY KEY (`ID_Producto`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Volcando datos para la tabla base_de_datos_de_ventas.productos: ~4 rows (aproximadamente)
/*!40000 ALTER TABLE `productos` DISABLE KEYS */;
INSERT INTO `productos` (`ID_Producto`, `Nombre`, `Precio`, `Categoria`, `Stock`) VALUES
	(1, 'Short Gucci', 15000, 'Indumentaria', 20),
	(2, 'Mayonesa', 697, 'Comestibles', 3),
	(4, 'Aceite de motor 15W40', 7000, 'Automovil', 100),
	(5, 'Pintura de uñas', 10000, 'Belleza', 20);
/*!40000 ALTER TABLE `productos` ENABLE KEYS */;

-- Volcando estructura para tabla base_de_datos_de_ventas.ventas
CREATE TABLE IF NOT EXISTS `ventas` (
  `ID_Ventas` int(11) NOT NULL AUTO_INCREMENT,
  `ID_Cliente` int(11) NOT NULL,
  `Fecha` date NOT NULL,
  `Total` int(11) NOT NULL,
  PRIMARY KEY (`ID_Ventas`),
  KEY `FK_ventas_clientes` (`ID_Cliente`),
  CONSTRAINT `FK_ventas_clientes` FOREIGN KEY (`ID_Cliente`) REFERENCES `clientes` (`ID_Cliente`)
) ENGINE=InnoDB AUTO_INCREMENT=19 DEFAULT CHARSET=utf8mb4;

-- Volcando datos para la tabla base_de_datos_de_ventas.ventas: ~7 rows (aproximadamente)
/*!40000 ALTER TABLE `ventas` DISABLE KEYS */;
INSERT INTO `ventas` (`ID_Ventas`, `ID_Cliente`, `Fecha`, `Total`) VALUES
	(12, 4, '2025-11-27', 13940),
	(13, 3, '2025-11-27', 100000),
	(14, 1, '2025-11-27', 6273),
	(15, 3, '2025-11-27', 6273),
	(16, 2, '2025-11-27', 6273),
	(17, 1, '2025-11-27', 150000),
	(18, 2, '2025-11-27', 2091);
/*!40000 ALTER TABLE `ventas` ENABLE KEYS */;

-- Volcando estructura para tabla base_de_datos_de_ventas.ventasitems
CREATE TABLE IF NOT EXISTS `ventasitems` (
  `ID_Ventaitems` int(11) NOT NULL AUTO_INCREMENT,
  `ID_Venta` int(11) NOT NULL,
  `ID_Producto` int(11) NOT NULL,
  `PrecioUnitario` int(11) NOT NULL,
  `Cantidad` int(11) NOT NULL,
  `PrecioTotal` int(11) NOT NULL,
  PRIMARY KEY (`ID_Ventaitems`),
  KEY `ventaF` (`ID_Venta`),
  KEY `productoF` (`ID_Producto`),
  CONSTRAINT `productoF` FOREIGN KEY (`ID_Producto`) REFERENCES `productos` (`ID_Producto`),
  CONSTRAINT `ventaF` FOREIGN KEY (`ID_Venta`) REFERENCES `ventas` (`ID_Ventas`)
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4;

-- Volcando datos para la tabla base_de_datos_de_ventas.ventasitems: ~7 rows (aproximadamente)
/*!40000 ALTER TABLE `ventasitems` DISABLE KEYS */;
INSERT INTO `ventasitems` (`ID_Ventaitems`, `ID_Venta`, `ID_Producto`, `PrecioUnitario`, `Cantidad`, `PrecioTotal`) VALUES
	(1, 12, 2, 697, 20, 13940),
	(2, 13, 5, 10000, 10, 100000),
	(3, 14, 2, 697, 9, 6273),
	(4, 15, 2, 697, 9, 6273),
	(5, 16, 2, 697, 9, 6273),
	(6, 17, 1, 15000, 10, 150000),
	(7, 18, 2, 697, 3, 2091);
/*!40000 ALTER TABLE `ventasitems` ENABLE KEYS */;

/*!40101 SET SQL_MODE=IFNULL(@OLD_SQL_MODE, '') */;
/*!40014 SET FOREIGN_KEY_CHECKS=IFNULL(@OLD_FOREIGN_KEY_CHECKS, 1) */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40111 SET SQL_NOTES=IFNULL(@OLD_SQL_NOTES, 1) */;
