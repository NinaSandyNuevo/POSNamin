CREATE TABLE [dbo].[Users] (
    [Username] NVARCHAR (30)  NOT NULL,
    [Password] NVARCHAR (255) NOT NULL,
    [Role]     NVARCHAR (20)  DEFAULT ('User') NOT NULL,
    UNIQUE NONCLUSTERED ([Username] ASC)
);

