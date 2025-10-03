-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Servidor: 127.0.0.1
-- Tiempo de generación: 03-10-2025 a las 12:25:02
-- Versión del servidor: 10.4.32-MariaDB
-- Versión de PHP: 8.0.30

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Base de datos: `db_entidades`
--

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_categoria`
--

CREATE TABLE `tbl_categoria` (
  `cat_id` int(10) UNSIGNED NOT NULL,
  `cat_nombre` varchar(100) NOT NULL,
  `cat_descripcion` varchar(255) NOT NULL,
  `cat_activa` tinyint(1) NOT NULL DEFAULT 1,
  `cat_fecha_creacion` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_520_ci;

--
-- Volcado de datos para la tabla `tbl_categoria`
--

INSERT INTO `tbl_categoria` (`cat_id`, `cat_nombre`, `cat_descripcion`, `cat_activa`, `cat_fecha_creacion`) VALUES
(1, 'Electrónica', 'Productos electrónicos y dispositivos', 1, '2025-10-03 06:36:49'),
(2, 'Computadoras', 'Laptops, desktops y accesorios', 1, '2025-10-03 06:36:49'),
(3, 'Smartphones', 'Teléfonos inteligentes', 1, '2025-10-03 06:36:49'),
(4, 'Audio', 'Auriculares y parlantes', 1, '2025-10-03 06:36:49'),
(5, 'Gaming', 'Productos para videojuegos', 1, '2025-10-03 06:36:49'),
(6, 'Accesorioss', 'Accesorios varios', 1, '2025-10-03 06:36:49'),
(7, 'Redes', 'Equipos de redes', 1, '2025-10-03 06:36:49'),
(8, 'pc', 'escritorio', 1, '2025-10-03 09:58:46');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_producto`
--

CREATE TABLE `tbl_producto` (
  `pro_id` int(10) UNSIGNED NOT NULL,
  `pro_nombre` varchar(100) NOT NULL,
  `pro_descripcion` varchar(255) NOT NULL,
  `pro_precio` decimal(10,2) NOT NULL,
  `pro_stock` int(10) UNSIGNED NOT NULL DEFAULT 0,
  `pro_activo` tinyint(1) NOT NULL DEFAULT 1,
  `pro_fecha_creacion` timestamp NOT NULL DEFAULT current_timestamp()
) ;

--
-- Volcado de datos para la tabla `tbl_producto`
--

INSERT INTO `tbl_producto` (`pro_id`, `pro_nombre`, `pro_descripcion`, `pro_precio`, `pro_stock`, `pro_activo`, `pro_fecha_creacion`) VALUES
(1, 'Laptop ASUS ROG Strix G15', 'LaptopS gaming AMD Ryzen 9 RTX 4060 16GB RAM', 1299.99, 14, 1, '2025-10-03 06:36:49'),
(2, 'iPhone 15 Pro Max 256GB', 'Smartphone Apple chip A17 Pro cámara 48MP', 1199.99, 30, 1, '2025-10-03 06:36:49'),
(3, 'Auriculares Sony WH-1000XM5', 'Auriculares inalámbricos cancelación de ruido', 349.99, 50, 1, '2025-10-03 06:36:49'),
(4, 'Mouse Logitech G Pro Wireless', 'Mouse gaming inalámbrico sensor HERO 25K', 89.99, 100, 1, '2025-10-03 06:36:49'),
(5, 'Teclado Razer BlackWidow V3', 'Teclado mecánico RGB switches Green', 139.99, 75, 1, '2025-10-03 06:36:49'),
(6, 'Router ASUS RT-AX88U', 'Router Wi-Fi 6 AX6000 dual-band', 299.99, 25, 1, '2025-10-03 06:36:49'),
(7, 'Monitor LG UltraGear 27', 'Monitor gaming 27 pulgadas 144Hz QHDS', 379.99, 40, 1, '2025-10-03 06:36:49'),
(9, 'pcs', 'nueva', 3.00, 3, 1, '2025-10-03 09:58:29');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_producto_categoria`
--

CREATE TABLE `tbl_producto_categoria` (
  `prc_id` int(10) UNSIGNED NOT NULL,
  `pro_id` int(10) UNSIGNED NOT NULL,
  `cat_id` int(10) UNSIGNED NOT NULL,
  `prc_activo` tinyint(1) NOT NULL DEFAULT 1,
  `prc_fecha_asignacion` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_520_ci;

--
-- Volcado de datos para la tabla `tbl_producto_categoria`
--

INSERT INTO `tbl_producto_categoria` (`prc_id`, `pro_id`, `cat_id`, `prc_activo`, `prc_fecha_asignacion`) VALUES
(1, 1, 1, 1, '2025-10-03 06:36:49'),
(2, 1, 2, 1, '2025-10-03 06:36:49'),
(3, 1, 5, 1, '2025-10-03 06:36:49'),
(4, 2, 1, 1, '2025-10-03 06:36:49'),
(5, 2, 3, 1, '2025-10-03 06:36:49'),
(6, 3, 1, 1, '2025-10-03 06:36:49'),
(7, 3, 4, 1, '2025-10-03 06:36:49'),
(8, 3, 6, 1, '2025-10-03 06:36:49'),
(9, 4, 1, 1, '2025-10-03 06:36:49'),
(10, 4, 5, 1, '2025-10-03 06:36:49'),
(11, 4, 6, 1, '2025-10-03 06:36:49'),
(12, 5, 1, 1, '2025-10-03 06:36:49'),
(13, 5, 5, 1, '2025-10-03 06:36:49'),
(14, 5, 6, 1, '2025-10-03 06:36:49'),
(15, 6, 1, 1, '2025-10-03 06:36:49'),
(16, 6, 7, 1, '2025-10-03 06:36:49'),
(17, 7, 1, 1, '2025-10-03 06:36:49'),
(18, 7, 2, 1, '2025-10-03 06:36:49'),
(19, 7, 5, 1, '2025-10-03 06:36:49'),
(23, 9, 8, 1, '2025-10-03 09:58:57');

--
-- Índices para tablas volcadas
--

--
-- Indices de la tabla `tbl_categoria`
--
ALTER TABLE `tbl_categoria`
  ADD PRIMARY KEY (`cat_id`),
  ADD UNIQUE KEY `cat_nombre` (`cat_nombre`),
  ADD KEY `idx_nombre` (`cat_nombre`),
  ADD KEY `idx_activa` (`cat_activa`);

--
-- Indices de la tabla `tbl_producto`
--
ALTER TABLE `tbl_producto`
  ADD PRIMARY KEY (`pro_id`),
  ADD UNIQUE KEY `pro_nombre` (`pro_nombre`),
  ADD KEY `idx_nombre` (`pro_nombre`),
  ADD KEY `idx_precio` (`pro_precio`),
  ADD KEY `idx_activo` (`pro_activo`);

--
-- Indices de la tabla `tbl_producto_categoria`
--
ALTER TABLE `tbl_producto_categoria`
  ADD PRIMARY KEY (`prc_id`),
  ADD UNIQUE KEY `uk_producto_categoria` (`pro_id`,`cat_id`),
  ADD KEY `idx_producto` (`pro_id`),
  ADD KEY `idx_categoria` (`cat_id`),
  ADD KEY `idx_activo` (`prc_activo`);

--
-- AUTO_INCREMENT de las tablas volcadas
--

--
-- AUTO_INCREMENT de la tabla `tbl_categoria`
--
ALTER TABLE `tbl_categoria`
  MODIFY `cat_id` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT de la tabla `tbl_producto`
--
ALTER TABLE `tbl_producto`
  MODIFY `pro_id` int(10) UNSIGNED NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de la tabla `tbl_producto_categoria`
--
ALTER TABLE `tbl_producto_categoria`
  MODIFY `prc_id` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=24;

--
-- Restricciones para tablas volcadas
--

--
-- Filtros para la tabla `tbl_producto_categoria`
--
ALTER TABLE `tbl_producto_categoria`
  ADD CONSTRAINT `tbl_producto_categoria_ibfk_1` FOREIGN KEY (`pro_id`) REFERENCES `tbl_producto` (`pro_id`) ON UPDATE CASCADE,
  ADD CONSTRAINT `tbl_producto_categoria_ibfk_2` FOREIGN KEY (`cat_id`) REFERENCES `tbl_categoria` (`cat_id`) ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
