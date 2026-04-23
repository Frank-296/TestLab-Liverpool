#nullable disable
namespace TestLab.Utilities;

public class DataPool
{
	public string Parameter { get; set; }

	public string Value { get; set; }

	public string Description { get; set; }
}

public class Mapper
{
    public static List<DataPool> MapData(byte[] testData)
    {
        var memoryStream = new MemoryStream(testData);
        var workBook = new XLWorkbook(memoryStream);
        var workSheet = workBook.Worksheet(1);

        return [.. from item in workSheet.RangeUsed().RowsUsed()
                let dataPool = new DataPool()
                {
                    Parameter = item.Cell(1).GetString(),
                    Value = item.Cell(2).GetString(),
                    Description = item.Cell(3).GetString()
                }
                select dataPool];
    }
}