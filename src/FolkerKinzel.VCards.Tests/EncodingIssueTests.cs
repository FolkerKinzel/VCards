namespace FolkerKinzel.VCards.Tests;

[TestClass]
public class EncodingIssueTests
{
    [TestMethod]
    public void EncodingIssueTest1()
    {
        var vCards = Vcf.Parse("BEGIN:VCARD\r\nVERSION:4.0\r\nFN:Bad\r\n" +
          "PHOTO:data:text/plain;charset=no-such-charset;base64,SGVsbG8=\r\nEND:VCARD\r\n");

        Assert.HasCount(1, vCards);
    }

}
