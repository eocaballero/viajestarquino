/*
MySQL Data Transfer
Source Host: localhost
Source Database: viajes
Target Host: localhost
Target Database: viajes
Date: 23/07/2013 16:20:42
*/

SET FOREIGN_KEY_CHECKS=0;
-- ----------------------------
-- Table structure for alumnos
-- ----------------------------
CREATE TABLE `alumnos` (
  `ALU_ID` bigint(20) NOT NULL auto_increment,
  `ALU_CON_ID` bigint(20) NOT NULL,
  `ALU_NOMBRE` varchar(100) NOT NULL,
  `ALU_DNI` bigint(20) default NULL,
  `ALU_FECHA_NACIMIENTO` date default NULL,
  `ALU_CUOTAS` bigint(20) default NULL,
  `ALU_MAIL` varchar(100) default NULL,
  `ALU_TELEFONO` varchar(20) default NULL,
  `ALU_OBSERVACIONES` text,
  `ALU_IMPORTE` decimal(10,2) default NULL,
  `ALU_ORDEN` bigint(20) default NULL,
  `ALU_BAJA` char(1) default NULL,
  `ALU_SENA` decimal(10,2) default NULL,
  PRIMARY KEY  (`ALU_ID`),
  KEY `FK_ALU_CON` (`ALU_CON_ID`),
  CONSTRAINT `FK_ALU_CON` FOREIGN KEY (`ALU_CON_ID`) REFERENCES `contratos` (`CON_ID`)
) ENGINE=InnoDB AUTO_INCREMENT=2039 DEFAULT CHARSET=latin1;

-- ----------------------------
-- Table structure for cobros
-- ----------------------------
CREATE TABLE `cobros` (
  `COB_ID` bigint(20) NOT NULL auto_increment,
  `COB_FECHA` date NOT NULL,
  `COB_ALU_ID` bigint(20) NOT NULL,
  `COB_OBSERVACIONES` text,
  `COB_MEDIO` varchar(100) NOT NULL,
  `COB_AJUSTE` decimal(10,2) default NULL,
  `COB_IMPORTE` decimal(10,2) NOT NULL,
  `COB_VARIOS` bigint(20) default NULL,
  `COB_FECHA_CARGA` datetime default NULL,
  PRIMARY KEY  (`COB_ID`),
  KEY `FK_COB_ALU` (`COB_ALU_ID`),
  CONSTRAINT `FK_COB_ALU` FOREIGN KEY (`COB_ALU_ID`) REFERENCES `alumnos` (`ALU_ID`)
) ENGINE=InnoDB AUTO_INCREMENT=4366 DEFAULT CHARSET=latin1;

-- ----------------------------
-- Table structure for cobros_detalle
-- ----------------------------
CREATE TABLE `cobros_detalle` (
  `COBD_ID` bigint(20) NOT NULL auto_increment,
  `COBD_COB_ID` bigint(20) NOT NULL,
  `COBD_CUO_ID` bigint(20) NOT NULL,
  `COBD_IMPORTE` decimal(10,2) NOT NULL,
  PRIMARY KEY  (`COBD_ID`),
  KEY `FK_COBD_COB` (`COBD_COB_ID`),
  KEY `FK_COBD_CUO` (`COBD_CUO_ID`),
  CONSTRAINT `FK_COBD_COB` FOREIGN KEY (`COBD_COB_ID`) REFERENCES `cobros` (`COB_ID`),
  CONSTRAINT `FK_COBD_CUO` FOREIGN KEY (`COBD_CUO_ID`) REFERENCES `cuotas` (`CUO_ID`)
) ENGINE=InnoDB AUTO_INCREMENT=5847 DEFAULT CHARSET=latin1;

-- ----------------------------
-- Table structure for cobros_medios
-- ----------------------------
CREATE TABLE `cobros_medios` (
  `COM_ID` bigint(20) NOT NULL,
  `COM_NOMBRE` varchar(100) NOT NULL,
  PRIMARY KEY  (`COM_ID`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- ----------------------------
-- Table structure for colegios
-- ----------------------------
CREATE TABLE `colegios` (
  `COL_ID` bigint(20) NOT NULL auto_increment,
  `COL_NOMBRE` varchar(100) NOT NULL,
  `COL_POBLACION` varchar(100) default NULL,
  `COL_MAIL` varchar(100) default NULL,
  `COL_TELEFONO` varchar(20) default NULL,
  `COL_CODIGO` varchar(4) default NULL,
  `COL_CODIGO_LOCALIDAD` varchar(4) default NULL,
  PRIMARY KEY  (`COL_ID`)
) ENGINE=InnoDB AUTO_INCREMENT=56 DEFAULT CHARSET=latin1;

-- ----------------------------
-- Table structure for configuraciones
-- ----------------------------
CREATE TABLE `configuraciones` (
  `CNF_CLAVE` varchar(100) NOT NULL,
  `CNF_VALOR` varchar(100) default NULL,
  PRIMARY KEY  (`CNF_CLAVE`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- ----------------------------
-- Table structure for contratos
-- ----------------------------
CREATE TABLE `contratos` (
  `CON_ID` bigint(20) NOT NULL auto_increment,
  `CON_COL_ID` bigint(20) NOT NULL,
  `CON_NOMBRE` varchar(100) NOT NULL,
  `CON_OBSERVACIONES` text,
  `CON_IMPORTE` decimal(10,2) NOT NULL,
  `CON_ANO` bigint(20) NOT NULL,
  `CON_NUMERO` varchar(20) default NULL,
  `CON_TIPO` varchar(100) default NULL,
  `CON_ANO_CONTRATO` bigint(20) default NULL,
  PRIMARY KEY  (`CON_ID`),
  KEY `FK_CON_COL` (`CON_COL_ID`),
  CONSTRAINT `FK_CON_COL` FOREIGN KEY (`CON_COL_ID`) REFERENCES `colegios` (`COL_ID`)
) ENGINE=InnoDB AUTO_INCREMENT=78 DEFAULT CHARSET=latin1;

-- ----------------------------
-- Table structure for contratos_bin
-- ----------------------------
CREATE TABLE `contratos_bin` (
  `CON_ID` bigint(20) NOT NULL,
  `CON_ARCHIVO` longblob,
  PRIMARY KEY  (`CON_ID`),
  CONSTRAINT `FK_CON_CON` FOREIGN KEY (`CON_ID`) REFERENCES `contratos` (`CON_ID`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- ----------------------------
-- Table structure for cuotas
-- ----------------------------
CREATE TABLE `cuotas` (
  `CUO_ID` bigint(20) NOT NULL auto_increment,
  `CUO_ALU_ID` bigint(20) NOT NULL,
  `CUO_NUMERO` bigint(20) NOT NULL,
  `CUO_VENCIMIENTO1` date default NULL,
  `CUO_VENCIMIENTO2` date default NULL,
  `CUO_VENCIMIENTO3` date default NULL,
  `CUO_IMPORTE1` decimal(10,2) default NULL,
  `CUO_IMPORTE2` decimal(10,2) default NULL,
  `CUO_IMPORTE3` decimal(10,2) default NULL,
  `CUO_COBRO_FECHA` date default NULL,
  `CUO_COBRO_IMPORTE` decimal(10,2) default NULL,
  `CUO_OBSERVACIONES` text,
  `CUO_COBRO_ESTADO` varchar(100) default NULL,
  `CUO_REFINANCIADA` char(1) default NULL,
  PRIMARY KEY  (`CUO_ID`),
  KEY `FK_CUO_ALU` (`CUO_ALU_ID`),
  CONSTRAINT `FK_CUO_ALU` FOREIGN KEY (`CUO_ALU_ID`) REFERENCES `alumnos` (`ALU_ID`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=35414 DEFAULT CHARSET=latin1;

-- ----------------------------
-- Table structure for hoja1
-- ----------------------------
CREATE TABLE `hoja1` (
  `Cliente` varchar(255) default NULL,
  `Cod cupon` varchar(255) default NULL,
  `CUOTA` bigint(20) default NULL,
  `Nombre` varchar(255) default NULL,
  `FECHA` varchar(255) default NULL,
  `Documento` varchar(255) default NULL,
  `Importe cupon` varchar(255) default NULL,
  `IMPORTE` varchar(255) default NULL,
  `Terminal` varchar(255) default NULL,
  `Nro seq` varchar(255) default NULL,
  `procesado` varchar(255) default NULL
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- ----------------------------
-- Table structure for ingresos
-- ----------------------------
CREATE TABLE `ingresos` (
  `ING_ID` bigint(20) NOT NULL auto_increment,
  `ING_FECHA` date NOT NULL,
  `ING_CONCEPTO` varchar(255) NOT NULL,
  `ING_IMPORTE` decimal(10,2) NOT NULL,
  `ING_MPG_ID` bigint(20) NOT NULL,
  `ING_OBSERVACIONES` text,
  `ING_FECHA_CARGA` datetime default NULL,
  PRIMARY KEY  (`ING_ID`),
  KEY `FK_ING_MPG` (`ING_MPG_ID`),
  CONSTRAINT `FK_ING_MPG` FOREIGN KEY (`ING_MPG_ID`) REFERENCES `medios_pagos` (`MPG_ID`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=latin1;

-- ----------------------------
-- Table structure for medios_pagos
-- ----------------------------
CREATE TABLE `medios_pagos` (
  `MPG_ID` bigint(20) NOT NULL auto_increment,
  `MPG_NOMBRE` varchar(100) NOT NULL,
  PRIMARY KEY  (`MPG_ID`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=latin1;

-- ----------------------------
-- Table structure for seguridad_auditorias
-- ----------------------------
CREATE TABLE `seguridad_auditorias` (
  `AUD_ID` bigint(20) NOT NULL auto_increment,
  `AUD_USR_ID` bigint(20) default NULL,
  `AUD_FECHA` datetime default NULL,
  `AUD_MOTIVO` varchar(100) default NULL,
  `AUD_TABLA` varchar(100) default NULL,
  `AUD_TABLA_ID` bigint(20) default NULL,
  `AUD_OBSERVACIONES` text,
  PRIMARY KEY  (`AUD_ID`)
) ENGINE=InnoDB AUTO_INCREMENT=58620 DEFAULT CHARSET=latin1;

-- ----------------------------
-- Table structure for seguridad_grupos
-- ----------------------------
CREATE TABLE `seguridad_grupos` (
  `GRP_ID` bigint(20) NOT NULL auto_increment,
  `GRP_NOMBRE` varchar(100) NOT NULL,
  PRIMARY KEY  (`GRP_ID`),
  UNIQUE KEY `UK_GRP` (`GRP_NOMBRE`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=latin1 COMMENT='InnoDB free: 4096 kB; InnoDB free: 3072 kB; InnoDB free: 102';

-- ----------------------------
-- Table structure for seguridad_gruposxopciones
-- ----------------------------
CREATE TABLE `seguridad_gruposxopciones` (
  `GOP_ID` bigint(20) NOT NULL auto_increment,
  `GOP_GRP_ID` bigint(20) NOT NULL,
  `GOP_OPC_CLAVE` varchar(100) NOT NULL,
  `GOP_EJECUTAR` char(1) NOT NULL,
  `GOP_AGREGAR` char(1) NOT NULL,
  `GOP_MODIFICAR` char(1) NOT NULL,
  `GOP_ELIMINAR` char(1) NOT NULL,
  `GOP_VER` char(1) NOT NULL,
  PRIMARY KEY  (`GOP_ID`),
  UNIQUE KEY `UK_GOP` (`GOP_GRP_ID`,`GOP_OPC_CLAVE`),
  KEY `FK_GOP_GRP` (`GOP_GRP_ID`),
  KEY `FK_GOP_OPC` (`GOP_OPC_CLAVE`),
  CONSTRAINT `FK_GOP_GRP` FOREIGN KEY (`GOP_GRP_ID`) REFERENCES `seguridad_grupos` (`GRP_ID`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `FK_GOP_OPC` FOREIGN KEY (`GOP_OPC_CLAVE`) REFERENCES `seguridad_opciones` (`OPC_CLAVE`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=20 DEFAULT CHARSET=latin1 COMMENT='InnoDB free: 4096 kB; InnoDB free: 3072 kB; (`GRP_ID`) REFER';

-- ----------------------------
-- Table structure for seguridad_opciones
-- ----------------------------
CREATE TABLE `seguridad_opciones` (
  `OPC_CLAVE` varchar(100) NOT NULL,
  `OPC_DESCRIPCION` varchar(100) NOT NULL,
  PRIMARY KEY  (`OPC_CLAVE`),
  UNIQUE KEY `UK_OPC` (`OPC_DESCRIPCION`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- ----------------------------
-- Table structure for seguridad_usuarios
-- ----------------------------
CREATE TABLE `seguridad_usuarios` (
  `USR_ID` bigint(20) NOT NULL auto_increment,
  `USR_LOGIN` varchar(10) NOT NULL,
  `USR_NOMBRE` varchar(100) NOT NULL,
  `USR_CLAVE` varchar(100) default NULL,
  PRIMARY KEY  (`USR_ID`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=latin1;

-- ----------------------------
-- Table structure for seguridad_usuariosxgrupos
-- ----------------------------
CREATE TABLE `seguridad_usuariosxgrupos` (
  `UGR_ID` bigint(20) NOT NULL auto_increment,
  `UGR_USR_ID` bigint(20) NOT NULL,
  `UGR_GRP_ID` bigint(20) NOT NULL,
  PRIMARY KEY  (`UGR_ID`),
  KEY `FK_UGR_GRP` (`UGR_GRP_ID`),
  KEY `FK_UGR_USR` (`UGR_USR_ID`),
  CONSTRAINT `FK_UGR_GRP` FOREIGN KEY (`UGR_GRP_ID`) REFERENCES `seguridad_grupos` (`GRP_ID`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `FK_UGR_USR` FOREIGN KEY (`UGR_USR_ID`) REFERENCES `seguridad_usuarios` (`USR_ID`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=latin1;

-- ----------------------------
-- Procedure structure for CARGAR_COBROS
-- ----------------------------
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `CARGAR_COBROS`(IN pID VARCHAR(100))
BEGIN

  DECLARE nCUOTA BIGINT;
  DECLARE nCOBRO BIGINT;

  SELECT MIN(CUOTA) INTO nCUOTA FROM HOJA1;

  WHILE COALESCE(nCUOTA, 0) > 0 DO

    INSERT INTO COBROS(COB_FECHA, COB_ALU_ID, COB_OBSERVACIONES, COB_MEDIO, COB_IMPORTE)
    SELECT STR_TO_DATE(FECHA, '%d/%m/%Y'), CUO_ALU_ID, CONCAT('PAGOFACIL PROCESADO - ', pID), 'PAGOFACIL', replace(IMPORTE, ',', '.')
    FROM HOJA1
    INNER JOIN CUOTAS ON CUO_ID = CUOTA AND CUO_ID = nCUOTA;

    SELECT LAST_INSERT_ID() INTO nCOBRO FROM COBROS LIMIT 1;

    INSERT INTO COBROS_DETALLE(COBD_COB_ID, COBD_CUO_ID, COBD_IMPORTE)
    SELECT nCOBRO, nCUOTA, replace(IMPORTE, ',', '.')
    FROM HOJA1 WHERE CUOTA = nCUOTA;

    DELETE FROM HOJA1 WHERE CUOTA = nCUOTA;

    SELECT MIN(CUOTA) INTO nCUOTA FROM HOJA1 ;

  END WHILE;

END;;
DELIMITER ;

-- ----------------------------
-- Records 
-- ----------------------------
INSERT INTO `configuraciones` VALUES ('BANCO_CUENTA', '123456');
INSERT INTO `configuraciones` VALUES ('BANCO_NUMERO', '2752');
INSERT INTO `configuraciones` VALUES ('BANCO_TIPO', '3');
INSERT INTO `configuraciones` VALUES ('PAGOFACIL_EMPRESA', '788');
INSERT INTO `configuraciones` VALUES ('PAGOFACIL_RECARGO', '5');
INSERT INTO `configuraciones` VALUES ('RECARGO2', '3');
INSERT INTO `configuraciones` VALUES ('RECARGO3', '6');
INSERT INTO `seguridad_grupos` VALUES ('1', 'ADMINISTRADORES');
INSERT INTO `seguridad_gruposxopciones` VALUES ('1', '1', 'COLEGIOS', 'S', 'S', 'S', 'S', 'S');
INSERT INTO `seguridad_gruposxopciones` VALUES ('2', '1', 'CONTRATOS', 'S', 'S', 'S', 'S', 'S');
INSERT INTO `seguridad_gruposxopciones` VALUES ('3', '1', 'SEGURIDAD_USUARIOS', 'S', 'S', 'S', 'S', 'S');
INSERT INTO `seguridad_gruposxopciones` VALUES ('4', '1', 'SEGURIDAD_GRUPOS', 'S', 'S', 'S', 'S', 'S');
INSERT INTO `seguridad_gruposxopciones` VALUES ('5', '1', 'ALUMNOS', 'S', 'S', 'S', 'S', 'S');
INSERT INTO `seguridad_gruposxopciones` VALUES ('6', '1', 'CUOTAS', 'S', 'S', 'S', 'S', 'S');
INSERT INTO `seguridad_gruposxopciones` VALUES ('7', '1', 'CUOTAS_GENERAR', 'S', 'S', 'S', 'S', 'S');
INSERT INTO `seguridad_gruposxopciones` VALUES ('8', '1', 'COBROS', 'S', 'S', 'S', 'S', 'S');
INSERT INTO `seguridad_opciones` VALUES ('ALUMNOS', 'ALUMNOS');
INSERT INTO `seguridad_opciones` VALUES ('COBROS', 'COBROS');
INSERT INTO `seguridad_opciones` VALUES ('COLEGIOS', 'COLEGIOS');
INSERT INTO `seguridad_opciones` VALUES ('CONTRATOS', 'CONTRATOS');
INSERT INTO `seguridad_opciones` VALUES ('CUOTAS', 'CUOTAS');
INSERT INTO `seguridad_opciones` VALUES ('CUOTAS_GENERAR', 'CUOTAS - GENERAR');
INSERT INTO `seguridad_opciones` VALUES ('AFIP', 'LISTADO DE COBROS AFIP');
INSERT INTO `seguridad_opciones` VALUES ('INGRESOS', 'OTROS INGRESOS - INGRESOS');
INSERT INTO `seguridad_opciones` VALUES ('MEDIOS_PAGOS', 'OTROS INGRESOS - MEDIOS DE PAGO');
INSERT INTO `seguridad_opciones` VALUES ('SEGURIDAD_GRUPOS', 'SEGURIDAD - GRUPOS');
INSERT INTO `seguridad_opciones` VALUES ('SEGURIDAD_USUARIOS', 'SEGURIDAD - USUARIOS');
INSERT INTO `seguridad_usuarios` VALUES ('1', 'ADMIN', 'ADMIN', '73acd9a5972130b75066c82595a1fae3');
INSERT INTO `seguridad_usuariosxgrupos` VALUES ('1', '1', '1');
