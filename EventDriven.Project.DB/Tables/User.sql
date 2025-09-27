CREATE TABLE [dbo].[Users]
(   
    [Username] NVARCHAR(30) NOT NULL UNIQUE,
    [Password] NVARCHAR(255) NOT NULL,         
    [Role] NVARCHAR(20) NOT NULL DEFAULT 'User' 
)