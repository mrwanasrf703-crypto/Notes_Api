-- ============================================
-- ≈‰‘«¡ ﬁ«⁄œ… «·»Ì«‰«  notes
-- ============================================
CREATE DATABASE notes;
GO

USE notes;
GO

-- ============================================
-- ≈‰‘«¡ ÃœÊ· note
-- ============================================
CREATE TABLE note
(
    id          INT IDENTITY(1,1) PRIMARY KEY,
    name        NVARCHAR(100)   NOT NULL,
    email       NVARCHAR(150)   NOT NULL,
    description NVARCHAR(MAX)   NULL,
    date        DATETIME        NOT NULL DEFAULT GETDATE()
);
GO


-- ============================================
-- ⁄—÷ «·»Ì«‰« 
-- ============================================
SELECT * FROM note;