use demo

CREATE FUNCTION CountWords(@sentence NVARCHAR(500))
RETURNS INT
AS
BEGIN
    DECLARE @count INT
    SET @count = LEN(@sentence) - LEN(REPLACE(@sentence, ' ', '')) + 1
    RETURN @count
END

SELECT dbo.CountWords('My name is Varudhini Adoor') AS COUNT
