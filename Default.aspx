<%@ Page Language="C#" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<script runat="server">

    protected void Page_Load(object sender, EventArgs e)
    {
        System.Data.DataSet DS;
        Basic ref_Basic = new Basic();
        DS=ref_Basic.DBAcc.DataSetSel(@"

            SELECT      [Symbol]
            FROM        [dbo].[Languages]
            WHERE       [isActive]=1
            ORDER BY    [isDefault] desc

                                        ");
        if (Request.RawUrl.IndexOf("[L]") > 0)
        {
            Response.Redirect(Request.RawUrl.Replace("[L]",DS.Tables[0].Rows[0][0].ToString()));
        }
        Response.Redirect(DS.Tables[0].Rows[0][0].ToString() + "/");
    }
</script>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        
    <div>
    






        <button type=submit id="Button1" type="button" value="button" />


























    </div>
    </form>
</body>
</html>
