-- =============================================================
-- Vue de lecture : vw_AmbulancierActiviteJour
-- Objectif : Fournir une projection simplifiee de l'activite
--            journaliere des ambulanciers pour le serveur MCP.
-- =============================================================
-- IMPORTANT : Adaptez cette vue a votre schema de base existant.
--             Les noms de tables et colonnes ci-dessous sont
--             indicatifs et doivent etre remplaces par les vrais
--             noms de votre systeme d'information.
-- =============================================================

CREATE OR ALTER VIEW [dbo].[vw_AmbulancierActiviteJour]
AS
SELECT
    s.SalarieId,
    s.Matricule,
    s.Nom,
    s.Prenom,
    CONCAT(s.Nom, ' ', s.Prenom)            AS NomComplet,
    a.AgenceId,
    ag.AgenceNom,
    s.CategorieId,
    cat.CategorieNom,
    act.DateTravail,
    act.HeureDebut,
    act.HeureFin,
    act.DureeHeures,
    act.NombreHeures,
    -- Reference semaine ISO : format "YYYY-Wnn"
    CONCAT(
        YEAR(act.DateTravail), '-W',
        RIGHT('0' + CAST(DATEPART(ISO_WEEK, act.DateTravail) AS VARCHAR(2)), 2)
    )                                         AS SemaineReference,
    -- Reference mois : format "YYYY-MM"
    FORMAT(act.DateTravail, 'yyyy-MM')        AS MoisReference,
    YEAR(act.DateTravail)                     AS AnneeReference
FROM
    dbo.Salaries           s
    INNER JOIN dbo.Activites      act ON act.SalarieId = s.SalarieId
    INNER JOIN dbo.Agences        ag  ON ag.AgenceId   = a.AgenceId
    INNER JOIN dbo.Categories     cat ON cat.CategorieId = s.CategorieId
    INNER JOIN dbo.Affectations   a   ON a.SalarieId   = s.SalarieId
WHERE
    -- Filtrer uniquement les ambulanciers (adapter le critere)
    cat.CategorieNom = 'Ambulancier'
    -- Rattachement au jour de prise de poste (regle MVP minuit)
    AND act.DateTravail = CAST(act.HeureDebut AS DATE);
GO
