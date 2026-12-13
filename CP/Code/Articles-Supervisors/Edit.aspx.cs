using System;
using System.Data;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class CP_ArticlesSupervisors_Edit : BASE_AdminPage
{
    public void Page_Load(object sender, EventArgs e)
    {
        #region Validation
        if (config_Admin_Level >= 1)
        {
            Response.Redirect("../Home/");
        }
        #endregion


        /////////////////////////////////////////////////////////////////////////
        btn_Delete.Attributes["onclick"] = "javascript:return confirm('Confirm Deletion');";
        ////////////////////////////////////////////////////////////////////////

        if (!Page.IsPostBack)
        {
            f_LoadDDLs();

            lbl_Title_isNew.Visible = false;
            lbl_Title_isEdit.Visible = false;

            if (Request.Params["ID"] != null && Request.Params["ID"].Trim() != "")
            {
                ui_Name_Nav.Visible = true;
                lbl_Title_isEdit.Visible = true;
                hdn_ID.Text = Request.Params["ID"];
                GetData();
                f_GetIDret();
                btn_Delete.Visible = true;
            }
            else
            {
                if (string.IsNullOrEmpty(Request.Params["ArticleID"]))
                {
                    Response.Redirect("../-Articles-Select/?isGet=1&Type=1" + "&retURL=" + Server.UrlEncode(Request.RawUrl));
                }
                //xxxxxxxxxxxx
                ui_Name_Nav.Visible = false;
                lbl_Title_isNew.Visible = true;
                //f_InsertNew();
            }
            f_set_Back_Hrefs();
        }
    }

    public void f_set_Back_Hrefs()
    {
        if (f_URL_Back_nav() != null)
            lnk_Back_nav.HRef = f_URL_Back_nav();

        if (f_URL_Back_btn() != null)
            lnk_Back_btn.HRef = f_URL_Back_btn();
    }

    protected void f_LoadDDLs()
    {
        string str_SQL = "";
        DataSet DS;
        ListItem li;

        #region //Load HEADER
        /*
        str_SQL = @"    

                        SELECT  dbo.[f_Articles_Title]( " + Basic.secureInt(Request.Params["ArticleID"]) + @"
                                                        ," + config_Lang_ID.ToString() + @"                             )
                                ,dbo.[f_Articles_ParentIDs](" + Basic.secureInt(Request.Params["ArticleID"]) + @",0)

                ";

        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        lnk_header_Articles.HRef = "../Articles/"
            + (DS.Tables[0].Rows[0][1] != Convert.DBNull ? "?Prnt=" + DS.Tables[0].Rows[0][1].ToString().Replace(",", ";") : "");
        lnk_header_Articles.InnerText = DS.Tables[0].Rows[0][0].ToString();
        */
        #endregion

        #region Load Article ID
        #region Get from Param
        if (!string.IsNullOrEmpty(Request.Params["ArticleID"]))
        {
            txt_Article_ID.Text = Request.Params["ArticleID"];
        }
        #endregion
        #endregion

        #region Load Admins
        str_SQL = @"    
                        SELECT      *
                        FROM        (   SELECT  [ID]
                                                ,[Name]
                                        FROM    [dbo].[Admins]
                                        WHERE   dbo.[f_AdminsPrivileges__EXISTS]([ID],3)=1
                                    ) AS [_]
                        ORDER BY    [Name] asc
                ";


        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        /////////////////////////////////
        li = ddl_Supervisor_Admin_ID.Items[0];
        ddl_Supervisor_Admin_ID.DataSource = DS;
        ddl_Supervisor_Admin_ID.DataMember = DS.Tables[0].TableName;
        ddl_Supervisor_Admin_ID.DataTextField = "Name";
        ddl_Supervisor_Admin_ID.DataValueField = "ID";
        ddl_Supervisor_Admin_ID.DataBind();
        ddl_Supervisor_Admin_ID.Items.Insert(0, li);
        /////////////////////////////////

        #region Get from Param
        if (!string.IsNullOrEmpty(Request.Params["SupervisorAdminID"]))
        {
            ddl_Supervisor_Admin_ID.SelectedValue = Request.Params["SupervisorAdminID"];
        }
        #endregion
        #endregion
    }

    protected void btn_Save_Click(object sender, EventArgs e)
    {
        f_Check_isLoggedIn();

        //-------------------------------------------------------------

        #region Validation
        bool bool_Valid = true;
        if (!bool_Valid)
        {
            return;
        }
        #endregion
        
        string str_SQL = "";

        string str_Article_ID = Basic.secureInt(txt_Article_ID.Text);
        string str_Supervisor_Admin_ID = ddl_Supervisor_Admin_ID.SelectedIndex > 0 ? Basic.secureInt(ddl_Supervisor_Admin_ID.SelectedValue) : "NULL";
        string str_From_On = txt_From_On.Text.Trim() != "" ? ("'" + Basic.secureDate(txt_From_On.Text) + "'") : "NULL";
        string str_To_On = txt_To_On.Text.Trim() != "" ? ("'" + Basic.secureDate(txt_To_On.Text) + "'") : "NULL";
        string str_isActive = cb_isActive.Checked ? "1" : "0";

        str_SQL+=@"
                    DECLARE @ID as bigint
                ";

        if (string.IsNullOrEmpty(hdn_ID.Text))
        {
            if (!Basic.bool_isTrue(ref_Basic.DBAcc.DataSetSel(@"

                    SELECT dbo.[f_AdminsCategories__EXISTS](    " + Basic.secureInt(config_AdminID) + @"
                                                                ,dbo.[f_Articles__CategoryID](   " + str_Article_ID + @"
                                                                                                    ,NULL
                                                                                                    ,NULL
                                                                                                    ,0
                                                                                                    ,999                    )   )

                                                            ").Tables[0].Rows[0][0]))
                return;

            //---------------------------------------------

            str_SQL += @"
                            SET @ID=dbo.[int_NtoMin](3,
                                            ( SELECT MAX([ID]) FROM [dbo].[Articles-Supervisors] )
                                                    )+1 

                            INSERT INTO [dbo].[Articles-Supervisors]
                                ([ID]
                                ,[Article_ID])
                            VALUES
                                (@ID
                                ," + str_Article_ID+@") 

                        ";
        }
        else
        {
            str_SQL += @"
                            SET @ID="+Basic.secureInt(hdn_ID.Text)+@"
                        ";
        }

        str_SQL += @"
                            UPDATE  [dbo].[Articles-Supervisors]
                            SET     [Supervisor_Admin_ID] = "+str_Supervisor_Admin_ID+@"
                                    ,[From_On] = "+str_From_On+@"
                                    ,[To_On] = "+str_To_On+@"
                                    ,[isActive] = "+str_isActive+@"
                            WHERE   [ID] = @ID 
                    ";

        str_SQL +=@"
                            SELECT @ID 
                ";

        string str_ID = ref_Basic.DBAcc.DataSetSel(str_SQL).Tables[0].Rows[0][0].ToString();
        str_SQL = "";

        //-------------------------------------------------

        f_GoTo_Back(hdn_ID.Text);
    }

    public void GetData()
    {
        DataSet DSSelectA = new DataSet();
        DataSet DS;
        //lbl_msg.Text = "";

        string str_SQL = "";
        str_SQL += @"       


                            DECLARE @ID as bigint
                            SET @ID=" + Basic.secureInt(Request.Params["ID"])+ @"


                            SELECT  [ID]
                                    ,[Article_ID]
                                    ,[Supervisor_Admin_ID]
                                    ,dbo.[f_Admins_Name]([Supervisor_Admin_ID]) as [Supervisor_Admin_Name]
                                    ,[From_On]
                                    ,[To_On]
                                    ,[isActive]
                            FROM    [dbo].[Articles-Supervisors]
                            WHERE   [ID]=@ID


                        ";
        DSSelectA = ref_Basic.DBAcc.DataSetSel(str_SQL);
        foreach (DataRow row in DSSelectA.Tables[0].Rows)
        {
            hdn_ID.Text = row["ID"] != Convert.DBNull ? row["ID"].ToString() : "";
            lbl_Name_Nav.InnerText = row["Supervisor_Admin_Name"].ToString();

            txt_Article_ID.Text = row["Article_ID"] != Convert.DBNull ? row["Article_ID"].ToString() : "";
            txt_Article_ID.Enabled = false;
            ddl_Supervisor_Admin_ID.SelectedValue = row["Supervisor_Admin_ID"] != Convert.DBNull ? row["Supervisor_Admin_ID"].ToString() : ddl_Supervisor_Admin_ID.Items[0].Value;
            
            txt_From_On.Text = row["From_On"] != Convert.DBNull ? Basic.f_DateTime_format_forEntry(row["From_On"]) : "";
            txt_To_On.Text = row["To_On"] != Convert.DBNull ? Basic.f_DateTime_format_forEntry(row["To_On"]) : "";
            cb_isActive.Checked = row["isActive"] == Convert.DBNull ? true : (Convert.ToBoolean(row["isActive"]) ? true : false);
        }
    }

    protected void btn_Delete_Click(object sender, EventArgs e)
    {
        f_Check_isLoggedIn();

        //-------------------------------------------------------------

        ui_err_DeleteFailed.Visible = false;
        //-------------------------------------------------
        try
        {
            ref_Basic.DBAcc.CommandExc(@"    

                        DELETE  
                        FROM    [dbo].[Articles-Supervisors]
                        WHERE   (   [From_On] is not NULL and 
                                    [From_On]>dbo.[OnAt-Now]()   ) and 
                                [ID]=" + Basic.secureInt(hdn_ID.Text) + @"



                        UPDATE  [dbo].[Articles-Supervisors]
                        SET     [To_On]=dbo.[OnAt-Now]()
                        WHERE   (   [From_On] is NULL or 
                                    [From_On]<=dbo.[OnAt-Now]()   ) and 
                                [ID]=" + Basic.secureInt(hdn_ID.Text) + @"

                                            ");
            //-----
            f_GoTo_Back(null);
        }
        catch
        {
            ui_err_DeleteFailed.Visible = true;
        }
    }

    protected void f_GetIDret()
    {
        if (Request.Params["IDret"] != null && Request.Params["retType"] != null)
        {
        }
    }
}
