-- =====================================================================
-- Script: seed_esports_reales.sql
-- Propósito: Poblar la DB local de REPORTEROS con equipos reales de
-- esports del ecosistema AUDV / FUFV, reemplazando los equipos ficticios.
-- Base de datos: reporteros (MySQL)
-- =====================================================================

USE reporteros;

-- ---------------------------------------------------------------------
-- 1. Equipos existentes (IDs 23-30): actualizar a nombres reales
-- ---------------------------------------------------------------------
UPDATE Equipos SET
    Nombre = 'Nacional eSports', Slug = 'nacional-esports', Region = 'Montevideo'
WHERE Id = 23;

UPDATE Equipos SET
    Nombre = 'Peñarol eSports', Slug = 'penarol-esports', Region = 'Montevideo'
WHERE Id = 24;

UPDATE Equipos SET
    Nombre = 'Racing eSports', Slug = 'racing-esports', Region = 'Montevideo'
WHERE Id = 25;

UPDATE Equipos SET
    Nombre = 'River Plate eSports', Slug = 'river-plate-esports', Region = 'Montevideo'
WHERE Id = 26;

UPDATE Equipos SET
    Nombre = 'Defensor Sporting eSports', Slug = 'defensor-sporting-esports', Region = 'Montevideo'
WHERE Id = 27;

UPDATE Equipos SET
    Nombre = 'Cerrito eSports', Slug = 'cerrito-esports', Region = 'Montevideo'
WHERE Id = 28;

UPDATE Equipos SET
    Nombre = 'Villa Española eSports', Slug = 'villa-espanola-esports', Region = 'Montevideo'
WHERE Id = 29;

UPDATE Equipos SET
    Nombre = 'Danubio eSports', Slug = 'danubio-esports', Region = 'Montevideo'
WHERE Id = 30;

-- ---------------------------------------------------------------------
-- 2. Equipos nuevos (IDs 101-111): insertar si no existen
-- ---------------------------------------------------------------------
INSERT INTO Equipos (Id, Nombre, Slug, Region, UrlLogo) VALUES
(101, 'Boston River eSports', 'boston-river-esports', 'Montevideo', NULL),
(102, 'De Rebote eSports', 'de-rebote-esports', 'Montevideo', NULL),
(103, 'Treinta y Tres eSports', 'treinta-y-tres-esports', 'Treinta y Tres', NULL),
(104, 'PDA esports EAFC', 'pda-esports-eafc', 'Montevideo', NULL),
(105, 'Sportivo Bella Italia eSports', 'sportivo-bella-italia-esports', 'Montevideo', NULL),
(106, 'Souls Esports', 'souls-esports', 'Montevideo', NULL),
(107, 'Snake Eaters eSports', 'snake-eaters-esports', 'Montevideo', NULL),
(108, 'Lynx Gaming eSports', 'lynx-gaming-esports', 'Montevideo', NULL),
(109, 'Team Evermeet eSports', 'team-evermeet-esports', 'Montevideo', NULL),
(110, 'Saihun eSports', 'saihun-esports', 'Montevideo', NULL),
(111, 'Ursus eSports', 'ursus-esports', 'Montevideo', NULL)
ON DUPLICATE KEY UPDATE
    Nombre = VALUES(Nombre),
    Slug = VALUES(Slug),
    Region = VALUES(Region),
    UrlLogo = VALUES(UrlLogo);

-- ---------------------------------------------------------------------
-- 3. Inscripciones de equipos en temporadas (EquiposTemporada)
-- Reemplazar IDs ficticios (7, 8) por IDs reales de esports
-- ---------------------------------------------------------------------

-- Temporada 3 - LoL 2026 Split 1
UPDATE EquiposTemporada SET EquipoId = 27 WHERE Id = 23 AND TemporadaId = 3;  -- Nacional eSports
UPDATE EquiposTemporada SET EquipoId = 28 WHERE Id = 24 AND TemporadaId = 3;  -- Peñarol eSports
UPDATE EquiposTemporada SET EquipoId = 25 WHERE Id = 25 AND TemporadaId = 3;  -- Racing eSports
UPDATE EquiposTemporada SET EquipoId = 26 WHERE Id = 26 AND TemporadaId = 3;  -- River Plate eSports
UPDATE EquiposTemporada SET EquipoId = 27 WHERE Id = 191 AND TemporadaId = 3; -- Defensor Sporting eSports
UPDATE EquiposTemporada SET EquipoId = 28 WHERE Id = 192 AND TemporadaId = 3; -- Cerrito eSports

-- Temporada 9 - LoL 2025 Split 2
UPDATE EquiposTemporada SET EquipoId = 27 WHERE Id = 51 AND TemporadaId = 9;
UPDATE EquiposTemporada SET EquipoId = 28 WHERE Id = 52 AND TemporadaId = 9;
UPDATE EquiposTemporada SET EquipoId = 25 WHERE Id = 53 AND TemporadaId = 9;
UPDATE EquiposTemporada SET EquipoId = 26 WHERE Id = 54 AND TemporadaId = 9;

-- Temporada 10 - LoL 2026 Split 2
UPDATE EquiposTemporada SET EquipoId = 101 WHERE Id = 55 AND TemporadaId = 10;
UPDATE EquiposTemporada SET EquipoId = 102 WHERE Id = 56 AND TemporadaId = 10;
UPDATE EquiposTemporada SET EquipoId = 103 WHERE Id = 57 AND TemporadaId = 10;
UPDATE EquiposTemporada SET EquipoId = 104 WHERE Id = 58 AND TemporadaId = 10;
UPDATE EquiposTemporada SET EquipoId = 105 WHERE Id = 59 AND TemporadaId = 10;
UPDATE EquiposTemporada SET EquipoId = 106 WHERE Id = 60 AND TemporadaId = 10;

-- Temporada 11 - CS2 2026
UPDATE EquiposTemporada SET EquipoId = 27 WHERE Id = 61 AND TemporadaId = 11;
UPDATE EquiposTemporada SET EquipoId = 28 WHERE Id = 62 AND TemporadaId = 11;
UPDATE EquiposTemporada SET EquipoId = 25 WHERE Id = 63 AND TemporadaId = 11;
UPDATE EquiposTemporada SET EquipoId = 26 WHERE Id = 64 AND TemporadaId = 11;
UPDATE EquiposTemporada SET EquipoId = 27 WHERE Id = 65 AND TemporadaId = 11;
UPDATE EquiposTemporada SET EquipoId = 28 WHERE Id = 66 AND TemporadaId = 11;

-- Temporada 12 - EA Sports FC 2026
UPDATE EquiposTemporada SET EquipoId = 105 WHERE Id = 67 AND TemporadaId = 12;
UPDATE EquiposTemporada SET EquipoId = 106 WHERE Id = 68 AND TemporadaId = 12;
UPDATE EquiposTemporada SET EquipoId = 101 WHERE Id = 69 AND TemporadaId = 12;
UPDATE EquiposTemporada SET EquipoId = 102 WHERE Id = 70 AND TemporadaId = 12;

-- Temporada 13 - Valorant 2026
UPDATE EquiposTemporada SET EquipoId = 27 WHERE Id = 71 AND TemporadaId = 13;
UPDATE EquiposTemporada SET EquipoId = 28 WHERE Id = 72 AND TemporadaId = 13;
UPDATE EquiposTemporada SET EquipoId = 107 WHERE Id = 73 AND TemporadaId = 13;
UPDATE EquiposTemporada SET EquipoId = 108 WHERE Id = 74 AND TemporadaId = 13;
UPDATE EquiposTemporada SET EquipoId = 109 WHERE Id = 75 AND TemporadaId = 13;
UPDATE EquiposTemporada SET EquipoId = 110 WHERE Id = 76 AND TemporadaId = 13;

-- ---------------------------------------------------------------------
-- 4. Partidos de esports: reemplazar equipos ficticios (7, 8) por reales
-- ---------------------------------------------------------------------

-- Temporada 3 - LoL 2026 Split 1
UPDATE Partidos SET EquipoLocalId = 27, EquipoVisitanteId = 28 WHERE Id = 25;
UPDATE Partidos SET EquipoLocalId = 29, EquipoVisitanteId = 30 WHERE Id = 26;

-- Temporada 9 - LoL 2025 Split 2
UPDATE Partidos SET EquipoLocalId = 27, EquipoVisitanteId = 28 WHERE Id = 42;
UPDATE Partidos SET EquipoLocalId = 29, EquipoVisitanteId = 30 WHERE Id = 43;

-- Temporada 10 - LoL 2026 Split 2
UPDATE Partidos SET EquipoLocalId = 101, EquipoVisitanteId = 102 WHERE Id = 44;
UPDATE Partidos SET EquipoLocalId = 103, EquipoVisitanteId = 104 WHERE Id = 45;
UPDATE Partidos SET EquipoLocalId = 109, EquipoVisitanteId = 110 WHERE Id = 52;
UPDATE Partidos SET EquipoLocalId = 111, EquipoVisitanteId = 105 WHERE Id = 54;

-- Temporada 12 - EA Sports FC 2026
UPDATE Partidos SET EquipoLocalId = 105, EquipoVisitanteId = 106 WHERE Id = 48;
UPDATE Partidos SET EquipoLocalId = 107, EquipoVisitanteId = 108 WHERE Id = 49;

-- Temporada 13 - Valorant 2026
UPDATE Partidos SET EquipoLocalId = 27, EquipoVisitanteId = 107 WHERE Id = 50;
UPDATE Partidos SET EquipoLocalId = 28, EquipoVisitanteId = 109 WHERE Id = 51;

-- ---------------------------------------------------------------------
-- 5. Verificación
-- ---------------------------------------------------------------------
SELECT 'Equipos esports:' AS info, COUNT(*) AS cantidad FROM Equipos WHERE Slug LIKE '%esports%' OR Slug IN ('de-rebote','souls-esports','snake-eaters','lynx-gaming','team-evermeet','saihun','ursus');

SELECT 'Inscripciones esports:' AS info, COUNT(*) AS cantidad FROM EquiposTemporada et
JOIN Equipos e ON et.EquipoId = e.Id
WHERE e.Slug LIKE '%esports%' OR e.Slug IN ('de-rebote','souls-esports','snake-eaters','lynx-gaming','team-evermeet','saihun','ursus');

SELECT 'Partidos esports:' AS info, COUNT(*) AS cantidad FROM Partidos p
JOIN Equipos el ON p.EquipoLocalId = el.Id
WHERE el.Slug LIKE '%esports%' OR el.Slug IN ('de-rebote','souls-esports','snake-eaters','lynx-gaming','team-evermeet','saihun','ursus');

-- =====================================================================
-- Fin del script
-- =====================================================================
