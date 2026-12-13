using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CP_WUC_Content_Photos : BASE_AdminUserControl
{
    public string str_Folder = "/Photos/Content";


    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void setVars(object _rel_Type, object _rel_ID)
    {
        hdn_rel_Type.Text = !Basic.isNULL(_rel_Type) ? Convert.ToInt32(_rel_Type).ToString() : "";
        hdn_rel_ID.Text = !Basic.isNULL(_rel_ID) ? Convert.ToInt32(_rel_ID).ToString() : "";
    }

    public void f_Load_Photos()
    {

        ref_Basic = ((BASE_AdminPage)this.Page).ref_Basic;
        DBAcc = ref_Basic.DBAcc;



        //////////////////////////////////////////////////////////////////////////////


        string str_SQL = "";
        DataSet DS;

        str_SQL += @"

            SELECT  [ID]
                    ,[rel_Type]
                    ,[rel_ID]
            FROM    [dbo].[Photos]
            WHERE   [rel_ID] is NULL or 
                    (
                        1=1 "
                            + (!string.IsNullOrEmpty(hdn_rel_Type.Text)?@" and 
                        [rel_Type]="+Basic.secureInt(hdn_rel_Type.Text):"")
                            +(!string.IsNullOrEmpty(hdn_rel_ID.Text)?@" and 
                        [rel_ID]="+Basic.secureInt(hdn_rel_ID.Text):"") + @"       
                    )

                    ";

        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        rptr_Photos_List.DataSource = DS;
        rptr_Photos_List.DataBind();
        #region Adding the confirm delete
        foreach (Control c in rptr_Photos_List.Items)
        {
            if (c.FindControl("btn_X") != null)
            {
                LinkButton lnkB = (LinkButton)c.FindControl("btn_X");
                lnkB.Attributes["onclick"] = "javascript:return confirm('Confirm Deletion');";
            }
        }
        #endregion

    }
    protected void btn_Photos_Add_Click(object sender, EventArgs e)
    {
        ((BASE_AdminPage)this.Page).f_Check_isLoggedIn();

        //-------------------------------------------------------------

        ref_Basic = ((BASE_AdminPage)this.Page).ref_Basic;
        DBAcc = ref_Basic.DBAcc;

        if (file_Photos_File.PostedFile == null || file_Photos_File.PostedFile.ContentLength <= 0)
        {
            err_File_rprd.Visible = true;
            return;
        }
        err_File_rprd.Visible = false;

        //-------------------------------------------------------------

        string str_SQL = "";

        str_SQL += @"

                    DECLARE @ID as bigint
                    SET @ID= dbo.int_NtoMin (3,
                            (   SELECT MAX([ID]) FROM [dbo].[Photos]     )
                                            )+1 

                    INSERT INTO [dbo].[Photos]
                        ([ID]
                        ,[rel_Type]
                        ,[rel_ID])
                    VALUES
                        (@ID
                        ," + (!string.IsNullOrEmpty(hdn_rel_Type.Text) ? Basic.secureInt(hdn_rel_Type.Text) : "NULL") + @"
                        ," + (!string.IsNullOrEmpty(hdn_rel_ID.Text) ? Basic.secureInt(hdn_rel_ID.Text) : "NULL") + @")

                        ";

        str_SQL += @"

                    SELECT @ID 

                ";

        
        string str_ID = ref_Basic.DBAcc.DataSetSel(str_SQL).Tables[0].Rows[0][0].ToString();
        str_SQL = "";

        #region Save File
        string str_FilesFolder = str_Folder
                                + (!string.IsNullOrEmpty(hdn_rel_Type.Text) ? "/" + hdn_rel_Type.Text.Trim() : "")
                                + (!string.IsNullOrEmpty(hdn_rel_Type.Text) && !string.IsNullOrEmpty(hdn_rel_ID.Text) ? "/" + hdn_rel_ID.Text.Trim() : "");
        if (file_Photos_File.PostedFile != null && file_Photos_File.PostedFile.ContentLength > 0)
        {
            #region Deal with file
            if (!System.IO.Directory.Exists(Request.MapPath(str_FilesFolder)))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(str_FilesFolder));
            }
            str_FilesFolder = str_FilesFolder + "/" + str_ID;
            if (!System.IO.Directory.Exists(Request.MapPath(str_FilesFolder)))
            {
                System.IO.Directory.CreateDirectory(Request.MapPath(str_FilesFolder));
            }
            
            file_Photos_File.PostedFile.SaveAs(Request.MapPath(str_FilesFolder) + "/" + "_." + ref_Basic.f_FileExtension(file_Photos_File.PostedFile.FileName));
            ((BASE_AdminPage)this.Page).f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + "_." + ref_Basic.f_FileExtension(file_Photos_File.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_MediumMaxWH"]), "S.png", str_FilesFolder + "/");
            ((BASE_AdminPage)this.Page).f_ImgRes_Save(Request.MapPath(str_FilesFolder )+ "/" + "_." + ref_Basic.f_FileExtension(file_Photos_File.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargeMaxWH"]), "M.png", str_FilesFolder + "/");
            ((BASE_AdminPage)this.Page).f_ImgRes_Save(Request.MapPath(str_FilesFolder) + "/" + "_." + ref_Basic.f_FileExtension(file_Photos_File.PostedFile.FileName), Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["WS_LargestMaxWH"]), "L.png", str_FilesFolder + "/");
            System.IO.File.Delete(Request.MapPath(str_FilesFolder) + "/" + "_." + ref_Basic.f_FileExtension(file_Photos_File.PostedFile.FileName));
            #endregion
        }
        #endregion

        //-------------------------------------------------------------

        f_Load_Photos();

    }
    protected void rptr_Photos_List_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        ((BASE_AdminPage)this.Page).f_Check_isLoggedIn();

        //-------------------------------------------------------------

        ref_Basic = ((BASE_AdminPage)this.Page).ref_Basic;
        DBAcc = ref_Basic.DBAcc;

        DataSet DS;
        DS = ref_Basic.DBAcc.DataSetSel(@"


                SELECT  [ID]
                        ,[rel_Type]
                        ,[rel_ID]
                FROM    [dbo].[Photos]
                WHERE   [ID]="+Basic.secureInt(e.CommandArgument.ToString())+@"


                                        ");
        DataRow DR = DS.Tables[0].Rows[0];

        switch (e.CommandName)
        {
            case "Delete":
                #region Delete Item
                try
                {
                    ref_Basic.DBAcc.DataSetSel(@"   
            
                        DELETE 
                        FROM    [dbo].[Photos]
                        WHERE   [ID] = " + Basic.secureInt(DR["ID"].ToString()) + @"

                                                ");
                }
                catch
                {
                    return;
                }
                //-----
                System.IO.Directory.Delete(Request.MapPath(str_Folder) + "/" + (!Convert.IsDBNull(DR["rel_Type"]) ? Convert.ToInt32(DR["rel_Type"]).ToString() + "/" : "") + (!Convert.IsDBNull(DR["rel_ID"]) ? Convert.ToInt32(DR["rel_ID"]).ToString() + "/" : "") + e.CommandArgument.ToString(), true);
                #endregion
                break;
        }

        //-------------------------------------------------------------

        f_Load_Photos();
    }
}