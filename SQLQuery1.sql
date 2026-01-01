-- 1. Autoriser la valeur nulle pour IsAgree pour éviter l'erreur DbUpdateException
ALTER TABLE [dbo].[AspNetUsers] ALTER COLUMN [IsAgree] BIT NULL;
GO

-- 2. Supprimer l'ancien rôle '1' s'il existe
DELETE FROM [dbo].[AspNetRoles] WHERE [Id] = '1';
GO

-- 3. Insérer le rôle USER avec un identifiant GUID standard (attendu par le code)
IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetRoles] WHERE [Name] = 'USER')
BEGIN
    INSERT INTO [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName])
    VALUES ('b0f80721-6a2d-4581-9f2d-8e9a22830f3a', 'USER', 'USER');
END
GO