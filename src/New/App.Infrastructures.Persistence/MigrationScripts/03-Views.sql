CREATE OR ALTER VIEW Common.vwBanks 
AS
SELECT B.Id,
	   B.Title,
	   CU.Id CreatedById,
	   CU.DisplayName CreatedByName,
	   B.CreatedAt,
	   MU.Id ModifiedById,
	   MU.DisplayName ModifiedByName,
	   B.ModifiedAt,
	   B.[Version]
	FROM Common.Banks B
		LEFT OUTER JOIN Core.Users CU ON(B.CreatedBy = CU.Id)
		LEFT OUTER JOIN Core.Users MU ON(B.ModifiedBy = MU.Id)
