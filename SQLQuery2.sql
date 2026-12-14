SELECT * FROM AuthorizedApplications;

INSERT INTO AuthorizedApplications (Audience)
VALUES ('MonClient');


SELECT Id, UserName
FROM AspNetUsers;

SELECT UserId, ClaimType, ClaimValue
FROM AspNetUserClaims;



SELECT Username, Token, Expires, IsRevoked
FROM RefreshTokens;


SELECT TOP 10
    Id,
    Token,
    TokenHash,
    Username,
    Expires,
    IsRevoked
FROM RefreshTokens;



SELECT TOP 10
    Id,
    Token,
    TokenHash,
    Username,
    Expires,
    IsRevoked
FROM RefreshTokens
ORDER BY Id DESC;

/*
Prochaine amélioration : nettoyer la base de données
Il reste une opération importante : supprimer l'ancienne colonne Token de la table RefreshTokens.
*/

SELECT
    COUNT(*) AS TotalTokens,
    SUM(CASE WHEN Token IS NOT NULL AND Token <> ''
        THEN 1 ELSE 0 END) AS TokensEnClair
FROM RefreshTokens;

-- Étape 1 — Vérifier les anciens jetons

UPDATE RefreshTokens
SET IsRevoked = 1
WHERE Token IS NOT NULL
  AND Token <> '';


-- Étape 2 — Vérifier le résultat

SELECT
    COUNT(*) AS TotalTokens,
    SUM(CASE WHEN Token IS NOT NULL AND Token <> ''
        THEN 1 ELSE 0 END) AS TokensEnClair,
    SUM(CASE WHEN IsRevoked = 1
        THEN 1 ELSE 0 END) AS TokensRevoques
FROM RefreshTokens;