using System;
using System.Data;
using System.Collections.Generic;

using System.Web;

/// <summary>
/// Summary description for BASE_Page
/// </summary>
public class __Content : BASE_Page
{
    Publisher_Article ref_Publisher_Article = new Publisher_Article();
    public object config_ArticleID;
    public string ival_TitleNav = null;
    public string ival_Banner = null;
    public string ival_Content = null;
    public DataRow DR_Article = null;
    public string config_ArticlesStructure_xcld = null;

    public __Content()
    {
    }
    public void Init()
    {
        config_ArticleID = Basic.f_URL_getParam(Request.RawUrl, "ArticleID");
        LoadArticleData();
    }

    public void Load()
    {
        ref_Publisher_Article.config_ArticlesStructure_xcld = config_ArticlesStructure_xcld;

        DataSet DS;

        #region Add visited
        if (!Basic.isNULL(config_User_ID))
        {
            ref_Basic.DBAcc.CommandExc(@"


                INSERT INTO [dbo].[Users-Articles]
                    ([User_ID]
                    ,[Article_ID]
                    ,[On])
                VALUES
                    ("+Basic.secureInt(config_User_ID)+@"
                    ," + Basic.secureInt(config_ArticleID) + @"
                    ,GETDATE())


                                    ");
        }
        #endregion

        #region GetSet Published HTML
        //Get Published HTML
        DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  dbo.[f_Published_HTML](
                                31
                                ," + Basic.secureInt(config_ArticleID) + @"
                                ," + Basic.secureInt(config_Lang_ID) + @"
                                ," + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "0") + @"
                                ,dbo.[OnAt-Now]()
                                            )

                SELECT  dbo.[f_Published_HTML](
                                33
                                ," + Basic.secureInt(config_ArticleID) + @"
                                ," + Basic.secureInt(config_Lang_ID) + @"
                                ," + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "0") + @"
                                ,dbo.[OnAt-Now]()
                                            )

                                      ");
        if (!Basic.f_DS_isEmpty(DS))
        {
            ival_TitleNav = DS.Tables[0].Rows[0][0].ToString();
            ival_Content = DS.Tables[1].Rows[0][0].ToString();
        }
        else
        {
            //Create published HTML
            ref_Publisher_Article.Load(config_Lang_ID, config_MembershipType_ID, config_Lang_Symb, config_LTR, config_ArticleID);
            ival_TitleNav = ref_Publisher_Article.ival_TitleNav;
            ival_Content = ref_Publisher_Article.ival_Content;
        }
        #endregion
        
        int int_indexS = -1, int_indexE = 0;
        string var_ArticleStructureID;
        while (true)
        {
            int_indexS = ival_Content.IndexOf("<!--QuizStructureID-", int_indexE);
            if (int_indexS >= 0)
            {
                int_indexS += 20;
                int_indexE = ival_Content.IndexOf("-->", int_indexS);
                var_ArticleStructureID = ival_Content.Substring(int_indexS, int_indexE - int_indexS);
                ival_Content = ival_Content.Replace("<!--QuizStructureID-" + var_ArticleStructureID + "-->", ArticleStructure_HTML(var_ArticleStructureID));
            }
            else
                break;
        }
    }

    public void LoadArticleData()
    {
        string str_retVal = "";
        string str_SQL =
            Basic_SQL()
            + @"

                DECLARE @MembershipType_ID bigint
                SET @MembershipType_ID=@User_MembershipType_ID

                DECLARE @Article_ID bigint
                SET @Article_ID=" + Basic.secureInt(config_ArticleID) + @"




                SELECT      *,
                            dbo.[f_Classifications_Name]([Classification_ID],@Lang_ID) as [Classification_Name],
                            dbo.[f_Classifications_hasImage](Classification_ID) as [Classification_hasImage],
                            CASE
                                WHEN [Category_ID] is not NULL THEN dbo.[f_Categories_FullName]([Category_ID],@Lang_ID)
                                WHEN [Parent_ID] is not NULL THEN dbo.[f_Categories_FullName](
                                                                        dbo.[f_Articles_CategoryID](
                                                                            dbo.[f_Articles__ParentID]([Parent_ID],999,0)
                                                                                                    )
                                                                        ,@Lang_ID
                                                                                             )
                                ELSE NULL
                                END as [Category_FullName]
                FROM        (
                                SELECT  *
                                        ,dbo.[f_Articles_Title]([ID],@Lang_ID) as [Title]
                                        ,dbo.[f_Articles_Description]([ID],@Lang_ID) as [Description]
                                        ,CASE 
                                            WHEN [Weight] is not NULL THEN 1
                                            ELSE 0
                                            END as [preOrder]
                                        ,dbo.[f_Articles__ClassificationID]([ID]) as [Classification_ID]
                                FROM    (
                                            SELECT  *
                                                    ,CASE
                                                        WHEN [isDirectItems]=1 THEN dbo.[f_Articles__LinkTarget]([ID])
                                                        ELSE NULL 
                                                        END as [Link_Target]
                                                    ,CASE
                                                        WHEN [isDirectItems]=1 THEN dbo.[f_Articles__LinkURL]([ID])
                                                        ELSE NULL 
                                                        END as [Link_URL]
                                                    ,0 as [*Type]
                                                    ,dbo.[f_Articles__isShow](   [ID]
                                                                                ,[From_OnAt]
                                                                                ,[To_OnAt]
                                                                                ,[Status]
                                                                                ,[Category_ID]
                                                                                ,[Parent_ID]
                                                                                ,[isActive]
                                                                                ,[isActive_sys]
                                                                                ,[Order]
                                                                                ,1
                                                                                ,@User_ID
                                                                                ,@User_MembershipType_ID
                                                                                ,@User_OnAt
                                                                                ,NULL
                                                                                ,NULL
                                                                                ,NULL
                                                                                ,NULL                       ) as [__isShow]
                                            FROM    [dbo].[Articles]
                                            WHERE   [ID]=@Article_ID 
                                        ) AS [_]
                                WHERE   [__isShow]>=0
                            ) AS [_]


                                                ";


        DataSet DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        //xxxxxxxxx
        if (Basic.f_DS_isEmpty(DS))
            return;
        //xxxxxxxxx
        
        DR_Article = DS.Tables[0].Rows[0];
    }
   
    public string Articles_ListType(DataTable _DT, object _sectionClass)
    {
        string str_retVal = "";

        //----------------------------

        str_retVal += @"
                    
                    <section class='feature-section "+(_sectionClass!=null?_sectionClass:"")+@"'>
                        <div class='auto-container'>
                            <div class='row'> 
 
                                ";
        foreach (DataRow DR in _DT.Rows)
        {
            str_retVal += Basic_Common.HTMLvals(Structure_itemHTML(DR["ListStructureTypeID"]), DR,config_Lang_Symb, config_LTR);
        }
        str_retVal += @"
 
 
 

                            </div>
                        </div>
                    </section>

            ";

        //----------------------------

        return str_retVal;
    }

    public string Basic_SQL()
    {
        return @"

                DECLARE @Lang_ID bigint
                SET @Lang_ID=" + Basic.secureInt(config_Lang_ID) + @"

                DECLARE @User_ID bigint
                SET @User_ID=" + (!Basic.isNULL(config_User_ID) ? Basic.secureInt(config_User_ID) : "NULL") + @"

                DECLARE @User_MembershipType_ID bigint
                SET @User_MembershipType_ID=" + (!Basic.isNULL(config_MembershipType_ID) ? Basic.secureInt(config_MembershipType_ID) : "NULL") + @"

                DECLARE @User_OnAt smalldatetime
                SET @User_OnAt=dbo.[OnAt-Now]()




                DECLARE @User__ID bigint
                SET @User__ID=@User_ID

                DECLARE @User__MembershipType_ID bigint
                SET @User__MembershipType_ID=@User_MembershipType_ID

                DECLARE @User__OnAt smalldatetime
                SET @User__OnAt=@User_OnAt


                ";
    }
    public string ArticleStructure_SQL(object _ID)
    {
        return @"

                SELECT      *,
                            [ID] as [ArticleStructure_ID],
                            [Article_ID],
                            CASE
                                WHEN [Quiz_ID] is not NULL THEN dbo.[f_UserQuiz__Info](     @User_ID
                                                                                            ,@User_MembershipType_ID
                                                                                            ,[Quiz_ID]              ) 
                                ELSE NULL
                                END as [UserQuiz__Info],
                            CASE
                                WHEN [Quiz_ID] is not NULL THEN dbo.[f_Quizzes__isShow](     [Quiz_ID]
                                                                                            ,@User_ID
                                                                                            ,@User_MembershipType_ID
                                                                                            ,@User_OnAt
                                                                                            ,[__isShow]                 )
                                ELSE NULL
                                END as [Quiz__isShow]
                FROM        (
                                SELECT  *
                                        ,CASE
                                            WHEN [Quiz_ID] is not NULL THEN dbo.[f_Quizzes_isQuiz]([Quiz_ID])
                                            ELSE NULL
                                            END as [Quiz_isQuiz]
                                FROM    (
                                            SELECT  [ID]
                                                    ,dbo.[f_ArticlesStructure_Title]([ID],@Lang_ID) as [Title]
                                                    ,dbo.[f_ArticlesStructure_Description]([ID],@Lang_ID) as [Description]
                                                    ,[Type_ID]
                                                    ,[Image_ext]
                                                    ,[BackColor]
                                                    ,[ForeColor]
                                                    ,[Order]
                                                    ,[Article_ID]
                                                    ,CASE
                                                        WHEN [Type_ID]=255 THEN dbo.[f_ArticleStructure_QuizID]([ID])
                                                        WHEN [Type_ID]=254 THEN dbo.[f_ArticleStructure_QuizID]([ID])
                                                        ELSE NULL
                                                        END as [Quiz_ID]
                                                    ,[__isShow]
                                            FROM    (   SELECT  *
                                                                ,dbo.[f_ArticlesStructure__isShow](  [ID]
                                                                                                    ,[Article_ID]
                                                                                                    ,[From_OnAt]
                                                                                                    ,[To_OnAt]
                                                                                                    ,[isActive]
                                                                                                    ,1
                                                                                                    ,@User_ID
                                                                                                    ,@User_MembershipType_ID
                                                                                                    ,@User_OnAt
                                                                                                    ,1                      ) as [__isShow]
                                                        FROM    [dbo].[ArticlesStructure]
                                                        WHERE   [ID]=" + Basic.secureInt(_ID)+@"
                                                    ) AS [_]
                                            WHERE   [__isShow]>=0
                                        ) AS [_]
                            ) AS [_]
                ORDER BY    [Order] asc

                ";
    }
    public string ArticleStructureItems_SQL(object _StructureID, object _ArticleID)
    {
        return @"

                SELECT      [ID]
                            ,dbo.[f_ArticlesStructureItems_Title]([ID],@Lang_ID) as [Title]
                            ,dbo.[f_ArticlesStructureItems_Title2]([ID],@Lang_ID) as [Title2]
                            ,dbo.[f_ArticlesStructureItems_Description]([ID],@Lang_ID) as [Description]
                            ,dbo.[f_ArticlesStructureItems_Content]([ID],@Lang_ID) as [Content]
                            ,dbo.[f_ArticlesStructureItems_LinkTxt]([ID],@Lang_ID) as [LinkTxt]
                            ,[Image_ext]
                            ,[Image2_ext]
                            ,[FileExtension]
                            ,[Order]
                            ,[Link_URL]
                            ,[Link_Target]
                            ,[Link_Type]
                            ,[isActive]
                            ,[by_Admin_ID]
                            ,[ArticleStructure_ID]
                            ," + Basic.secureInt(_ArticleID) + @" as [Article_ID]
                            ,1 as [*Type]
                FROM        [dbo].[ArticlesStructure_Items]
                WHERE       [ArticleStructure_ID]=" + Basic.secureInt(_StructureID) + @" and 
                            dbo.[f_ArticlesStructureItems__isShow]( [ID]
                                                                    ,[ArticleStructure_ID]
                                                                    ,[From_OnAt]
                                                                    ,[To_OnAt]
                                                                    ,[isActive]
                                                                    ,1
                                                                    ,@User_ID
                                                                    ,@User_MembershipType_ID
                                                                    ,@User_OnAt
                                                                    ,1                      )=1
                ORDER BY    [Order] asc

            ";
    }

    public string ArticleStructure_HTML(object _ID)
    {
        string str_retVal = "";
        string str_SQL =
            Basic_SQL()
            + ArticleStructure_SQL(_ID);
        

        DataSet DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        //xxxxxxxxx
        if(Basic.f_DS_isEmpty(DS))
            return str_retVal;
        //xxxxxxxxx

        foreach (DataRow DR in DS.Tables[0].Rows)
        {
            #region Form Style
            string str_Style = "";
            if (!Basic.isNULL(DR["BackColor"]))
            {
                str_Style += "background-color:" + DR["BackColor"].ToString() + ";";
            }
            if (!Basic.isNULL(DR["ForeColor"]))
            {
                str_Style += "ForeColor:" + DR["ForeColor"].ToString() + ";";
                str_Style += "Color:" + DR["ForeColor"].ToString() + ";";
            }
            if (Basic.bool_isTrue(DR["Image_ext"]))
            {
                str_Style += "background: url(\"/Photos/Articles/" + DR["Article_ID"].ToString() + "/Structure/" + DR["ID"].ToString() + "/image/L.png\") no-repeat; background-size: cover; background-clip: border-box; background-position: center;";
            }
            #endregion

            //-----------

            str_retVal += Structure_outerHTML(DR["Type_ID"], DR);

            string arr_ItemHTML="";
            switch (Convert.ToInt32(DR["Type_ID"]))
            {
                case 254:
                case 255:
                    arr_ItemHTML = QuizItems_HTML(DR);
                    break;
                default:
                    break;
            }
            str_retVal = str_retVal.Replace("[!--Style--]", str_Style)
                .Replace("[--Title--]",!Basic.isNULL(DR["Title"])?"<h2 class='-Structure-Title'>"+DR["Title"].ToString()+"</h2>":"")
                .Replace("[--Description--]", !Basic.isNULL(DR["Description"]) ? "<h6 class='-Structure-Description'>" + DR["Description"].ToString() + "</h6>" : "")
                .Replace("<!--+Items-->", arr_ItemHTML);

        }

        return str_retVal;
    }
    public string Structure_outerHTML(object _StructureType, DataRow _ArticleStructure_DR)
    {
        string str_retVal = "";
        
        #region Form Outer
        switch (Convert.ToInt32(_StructureType))
        {
            case 255:   //Quiz
                bool var_HideQuiz = true;
                #region xxxxx
                if (!string.IsNullOrEmpty(Request.Params["QuizID"]))
                {
                    str_retVal += Quiz_HTML(Request.Params["QuizID"]);
                }
                else
                {
                    str_retVal += @"
                                        <div class='col-md-12 -Quiz' [--HideQuiz--]>
                                    ";

                    if (!string.IsNullOrEmpty(_ArticleStructure_DR["UserQuiz__Info"].ToString()))
                    {
                        str_retVal += @"
                                            <div class='col-md-12 -_Info'>
                                    ";
                        foreach (string str in _ArticleStructure_DR["UserQuiz__Info"].ToString().Split(new char[] { '|' })[3].Split(new char[] { '¶' }))
                        {
                            if (string.IsNullOrEmpty(str)
                                || str.Split(new char[] { '§' }).Length <= 0)
                                continue;

                            //xxxxxxxxxxxxx

                            str_retVal += @"
                                                <table border=0 cellpadding=0 cellspacing=0 class='-item'>
                                                <tr>
                                                <td><i class='-icon -_M -_Sub'>" + "<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"question-circle\" class=\"svg-inline--fa fa-question-circle fa-w-16\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 512 512\"><path fill=\"currentColor\" d=\"M504 256c0 136.997-111.043 248-248 248S8 392.997 8 256C8 119.083 119.043 8 256 8s248 111.083 248 248zM262.655 90c-54.497 0-89.255 22.957-116.549 63.758-3.536 5.286-2.353 12.415 2.715 16.258l34.699 26.31c5.205 3.947 12.621 3.008 16.665-2.122 17.864-22.658 30.113-35.797 57.303-35.797 20.429 0 45.698 13.148 45.698 32.958 0 14.976-12.363 22.667-32.534 33.976C247.128 238.528 216 254.941 216 296v4c0 6.627 5.373 12 12 12h56c6.627 0 12-5.373 12-12v-1.333c0-28.462 83.186-29.647 83.186-106.667 0-58.002-60.165-102-116.531-102zM256 338c-25.365 0-46 20.635-46 46 0 25.364 20.635 46 46 46s46-20.636 46-46c0-25.365-20.635-46-46-46z\"></path></svg>" + @"</i></td>
                                                <td>" + Basic_Common.f_TXT(3, (int)config_Lang_ID).Replace("<spc1>", " ").Replace("<spc2>", " ") + @":</td>
                                                <!--<td><i class='-icon -_M -_Sub'>" + str.Split(new char[] { '§' })[1] + @"</i></td>-->
                                                <td><span class='X-MainTXT'>" + str.Split(new char[] { '§' })[2] + @"</span></td>
                                                </tr>
                                                </table>
                                    ";

                            var_HideQuiz = false;
                        }
                        if ((new Basic_Common()).f_isLoggedIn(false))
                        {
                            str_retVal += @"

                                                <table border=0 cellpadding=0 cellspacing=0 class='-item'>
                                                <tr>
                                                <td><i class='-icon -_M -_Sub'><svg aria-hidden='true' focusable='false' data-prefix='fas' data-icon='sync' class='svg-inline--fa fa-sync fa-w-16' role='img' xmlns='http://www.w3.org/2000/svg' viewBox='0 0 512 512'><path fill='currentColor' d='M440.65 12.57l4 82.77A247.16 247.16 0 0 0 255.83 8C134.73 8 33.91 94.92 12.29 209.82A12 12 0 0 0 24.09 224h49.05a12 12 0 0 0 11.67-9.26 175.91 175.91 0 0 1 317-56.94l-101.46-4.86a12 12 0 0 0-12.57 12v47.41a12 12 0 0 0 12 12H500a12 12 0 0 0 12-12V12a12 12 0 0 0-12-12h-47.37a12 12 0 0 0-11.98 12.57zM255.83 432a175.61 175.61 0 0 1-146-77.8l101.8 4.87a12 12 0 0 0 12.57-12v-47.4a12 12 0 0 0-12-12H12a12 12 0 0 0-12 12V500a12 12 0 0 0 12 12h47.35a12 12 0 0 0 12-12.6l-4.15-82.57A247.17 247.17 0 0 0 255.83 504c121.11 0 221.93-86.92 243.55-201.82a12 12 0 0 0-11.8-14.18h-49.05a12 12 0 0 0-11.67 9.26A175.86 175.86 0 0 1 255.83 432z'></path></svg></i></td>
                                                <td>" + Basic_Common.f_TXT(4, (int)config_Lang_ID).Replace("<spc1>", " ").Replace("<spc2>", " ") + @":</td>
                                                <td><span class='X-MainTXT'>" + Convert.ToDouble(_ArticleStructure_DR["UserQuiz__Info"].ToString().Split(new char[] { '|' })[6]).ToString() + @"/" + Convert.ToString(Convert.ToDouble(_ArticleStructure_DR["UserQuiz__Info"].ToString().Split(new char[] { '|' })[4]) + (Convert.ToDouble(_ArticleStructure_DR["UserQuiz__Info"].ToString().Split(new char[] { '|' })[5]) >= 0 ? Convert.ToDouble(_ArticleStructure_DR["UserQuiz__Info"].ToString().Split(new char[] { '|' })[5]) : 0)) + @"</span></td>
                                                </tr>
                                                </table>

                                                <table border=0 cellpadding=0 cellspacing=0 class='-item'>
                                                <tr>
                                                <td><i class='-icon -_M -_Sub'><svg aria-hidden='true' focusable='false' data-prefix='fas' data-icon='coins' class='svg-inline--fa fa-coins fa-w-16' role='img' xmlns='http://www.w3.org/2000/svg' viewBox='0 0 512 512'><path fill='currentColor' d='M0 405.3V448c0 35.3 86 64 192 64s192-28.7 192-64v-42.7C342.7 434.4 267.2 448 192 448S41.3 434.4 0 405.3zM320 128c106 0 192-28.7 192-64S426 0 320 0 128 28.7 128 64s86 64 192 64zM0 300.4V352c0 35.3 86 64 192 64s192-28.7 192-64v-51.6c-41.3 34-116.9 51.6-192 51.6S41.3 334.4 0 300.4zm416 11c57.3-11.1 96-31.7 96-55.4v-42.7c-23.2 16.4-57.3 27.6-96 34.5v63.6zM192 160C86 160 0 195.8 0 240s86 80 192 80 192-35.8 192-80-86-80-192-80zm219.3 56.3c60-10.8 100.7-32 100.7-56.3v-42.7c-35.5 25.1-96.5 38.6-160.7 41.8 29.5 14.3 51.2 33.5 60 57.2z'></path></svg></i></td>
                                                <td>" + Basic_Common.f_TXT(5, (int)config_Lang_ID).Replace("<spc1>", " ").Replace("<spc2>", " ") + @":</td>
                                                <td><span class='X-MainTXT'>" + Convert.ToDouble(_ArticleStructure_DR["UserQuiz__Info"].ToString().Split(new char[] { '|' })[7]) + @"</span></td>
                                                </tr>
                                                </table>

                                            </div>

                                        ";
                        }
                    }

                    if(!Basic.isNULL(_ArticleStructure_DR["Quiz__isShow"]))
                    {
                        str_retVal+=@"


                                            <div class='col-md-12 -_Info'>"
                                                        + (_ArticleStructure_DR["UserQuiz__Info"].ToString().Split(new char[] { '|' })[2].Trim() == "1" ? @"
                                                <i class='-_sub -_isMust -item'>
                                                <svg aria-hidden='true' focusable='false' data-prefix='fas' data-icon='asterisk' class='svg-inline--fa fa-asterisk fa-w-16' role='img' xmlns='http://www.w3.org/2000/svg' viewBox='0 0 512 512'><path fill='currentColor' d='M478.21 334.093L336 256l142.21-78.093c11.795-6.477 15.961-21.384 9.232-33.037l-19.48-33.741c-6.728-11.653-21.72-15.499-33.227-8.523L296 186.718l3.475-162.204C299.763 11.061 288.937 0 275.48 0h-38.96c-13.456 0-24.283 11.061-23.994 24.514L216 186.718 77.265 102.607c-11.506-6.976-26.499-3.13-33.227 8.523l-19.48 33.741c-6.728 11.653-2.562 26.56 9.233 33.037L176 256 33.79 334.093c-11.795 6.477-15.961 21.384-9.232 33.037l19.48 33.741c6.728 11.653 21.721 15.499 33.227 8.523L216 325.282l-3.475 162.204C212.237 500.939 223.064 512 236.52 512h38.961c13.456 0 24.283-11.061 23.995-24.514L296 325.282l138.735 84.111c11.506 6.976 26.499 3.13 33.227-8.523l19.48-33.741c6.728-11.653 2.563-26.559-9.232-33.036z'></path></svg>
                                                </i>" : "")
                                                      + (Convert.ToInt32(_ArticleStructure_DR["Quiz__isShow"]) == -11 ? @"
                                                <a class='btn flat-btn color-bg -_noArrow -item' href='../Login/?retURL="+ Server.UrlEncode(Request.RawUrl) +@"' ><span>" + Basic_Common.f_TXT(8, (int)config_Lang_ID).Replace("<spc1>", " ") + "</span></a>" : "")
                                                    + (Convert.ToInt32(_ArticleStructure_DR["Quiz__isShow"]) == -1 ? @"
                                                <!--<a class='btn flat-btn color-bg -_noArrow -item ajax'><span>" + "<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"lock\" class=\"svg-inline--fa fa-lock fa-w-14\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 448 512\"><path fill=\"currentColor\" d=\"M400 224h-24v-72C376 68.2 307.8 0 224 0S72 68.2 72 152v72H48c-26.5 0-48 21.5-48 48v192c0 26.5 21.5 48 48 48h352c26.5 0 48-21.5 48-48V272c0-26.5-21.5-48-48-48zm-104 0H152v-72c0-39.7 32.3-72 72-72s72 32.3 72 72v72z\"></path></svg>" + "</span></a>-->" : "")
                                                    + (Convert.ToInt32(_ArticleStructure_DR["Quiz__isShow"]) == 0 ? @"
                                                <!--<a class='btn flat-btn color-bg -_noArrow -item ajax' href='../../Control/Quiz/bonusTrials-Add/?QuizID=" + _ArticleStructure_DR["Quiz_ID"].ToString() + "&retURL=" + Server.UrlEncode(Request.RawUrl) + "'><span>" + "<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"sync-alt\" class=\"svg-inline--fa fa-sync-alt fa-w-16\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 512 512\"><path fill=\"currentColor\" d=\"M370.72 133.28C339.458 104.008 298.888 87.962 255.848 88c-77.458.068-144.328 53.178-162.791 126.85-1.344 5.363-6.122 9.15-11.651 9.15H24.103c-7.498 0-13.194-6.807-11.807-14.176C33.933 94.924 134.813 8 256 8c66.448 0 126.791 26.136 171.315 68.685L463.03 40.97C478.149 25.851 504 36.559 504 57.941V192c0 13.255-10.745 24-24 24H345.941c-21.382 0-32.09-25.851-16.971-40.971l41.75-41.749zM32 296h134.059c21.382 0 32.09 25.851 16.971 40.971l-41.75 41.75c31.262 29.273 71.835 45.319 114.876 45.28 77.418-.07 144.315-53.144 162.787-126.849 1.344-5.363 6.122-9.15 11.651-9.15h57.304c7.498 0 13.194 6.807 11.807 14.176C478.067 417.076 377.187 504 256 504c-66.448 0-126.791-26.136-171.315-68.685L48.97 471.03C33.851 486.149 8 475.441 8 454.059V320c0-13.255 10.745-24 24-24z\"></path></svg>" + "</span></a>-->" : "")
                                                    + (Convert.ToInt32(_ArticleStructure_DR["Quiz__isShow"]) == 10 ? @"
                                                <!--<a class='btn flat-btn color-bg -_noArrow -item ajax -_Done' " + (Basic.bool_isTrue(_ArticleStructure_DR["Quiz_isQuiz"]) ? "href='../User-Quizzes Redo/" : "") + "' ><span>" + "<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"sync-alt\" class=\"svg-inline--fa fa-sync-alt fa-w-16\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 512 512\"><path fill=\"currentColor\" d=\"M370.72 133.28C339.458 104.008 298.888 87.962 255.848 88c-77.458.068-144.328 53.178-162.791 126.85-1.344 5.363-6.122 9.15-11.651 9.15H24.103c-7.498 0-13.194-6.807-11.807-14.176C33.933 94.924 134.813 8 256 8c66.448 0 126.791 26.136 171.315 68.685L463.03 40.97C478.149 25.851 504 36.559 504 57.941V192c0 13.255-10.745 24-24 24H345.941c-21.382 0-32.09-25.851-16.971-40.971l41.75-41.749zM32 296h134.059c21.382 0 32.09 25.851 16.971 40.971l-41.75 41.75c31.262 29.273 71.835 45.319 114.876 45.28 77.418-.07 144.315-53.144 162.787-126.849 1.344-5.363 6.122-9.15 11.651-9.15h57.304c7.498 0 13.194 6.807 11.807 14.176C478.067 417.076 377.187 504 256 504c-66.448 0-126.791-26.136-171.315-68.685L48.97 471.03C33.851 486.149 8 475.441 8 454.059V320c0-13.255 10.745-24 24-24z\"></path></svg>" + "</span></a>-->" : "")
                                                    + (Convert.ToInt32(_ArticleStructure_DR["Quiz__isShow"]) == 1 ? @"
                                                <a class='btn flat-btn color-bg -_noArrow -item ajax " + (!Basic.bool_isTrue(_ArticleStructure_DR["Quiz__isShow"]) ? "-_Done" : "") + @"' href='" + Basic.f_URL_addParams("../Quiz/", "QuizID=" + _ArticleStructure_DR["Quiz_ID"].ToString()) + @"'><span>" + Basic_Common.f_TXT(2, (int)config_Lang_ID).Replace("<spc1>", " ") + "<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"edit\" class=\"svg-inline--fa fa-edit fa-w-18\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 576 512\"><path fill=\"currentColor\" d=\"M402.6 83.2l90.2 90.2c3.8 3.8 3.8 10 0 13.8L274.4 405.6l-92.8 10.3c-12.4 1.4-22.9-9.1-21.5-21.5l10.3-92.8L388.8 83.2c3.8-3.8 10-3.8 13.8 0zm162-22.9l-48.8-48.8c-15.2-15.2-39.9-15.2-55.2 0l-35.4 35.4c-3.8 3.8-3.8 10 0 13.8l90.2 90.2c3.8 3.8 10 3.8 13.8 0l35.4-35.4c15.2-15.3 15.2-40 0-55.2zM384 346.2V448H64V128h229.8c3.2 0 6.2-1.3 8.5-3.5l40-40c7.6-7.6 2.2-20.5-8.5-20.5H48C21.5 64 0 85.5 0 112v352c0 26.5 21.5 48 48 48h352c26.5 0 48-21.5 48-48V306.2c0-10.7-12.9-16-20.5-8.5l-40 40c-2.2 2.3-3.5 5.3-3.5 8.5z\"></path></svg>" + "</span></a>" : "")
                                                    + (Convert.ToInt32(_ArticleStructure_DR["Quiz__isShow"]) == 11 ? @"
                                                <a class='btn flat-btn color-bg -_noArrow -item ajax " + (!Basic.bool_isTrue(_ArticleStructure_DR["Quiz__isShow"]) ? "-_Done" : "") + @"' href='" + Basic.f_URL_addParams("../Quiz/", "QuizID=" + _ArticleStructure_DR["Quiz_ID"].ToString()) + @"'><span>" + Basic_Common.f_TXT(2, (int)config_Lang_ID).Replace("<spc1>", " ") + "<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"edit\" class=\"svg-inline--fa fa-edit fa-w-18\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 576 512\"><path fill=\"currentColor\" d=\"M402.6 83.2l90.2 90.2c3.8 3.8 3.8 10 0 13.8L274.4 405.6l-92.8 10.3c-12.4 1.4-22.9-9.1-21.5-21.5l10.3-92.8L388.8 83.2c3.8-3.8 10-3.8 13.8 0zm162-22.9l-48.8-48.8c-15.2-15.2-39.9-15.2-55.2 0l-35.4 35.4c-3.8 3.8-3.8 10 0 13.8l90.2 90.2c3.8 3.8 10 3.8 13.8 0l35.4-35.4c15.2-15.3 15.2-40 0-55.2zM384 346.2V448H64V128h229.8c3.2 0 6.2-1.3 8.5-3.5l40-40c7.6-7.6 2.2-20.5-8.5-20.5H48C21.5 64 0 85.5 0 112v352c0 26.5 21.5 48 48 48h352c26.5 0 48-21.5 48-48V306.2c0-10.7-12.9-16-20.5-8.5l-40 40c-2.2 2.3-3.5 5.3-3.5 8.5z\"></path></svg>" + "</span></a>" : "")
                                                    + (Convert.ToInt32(_ArticleStructure_DR["Quiz__isShow"]) == 9 ? @"
                                                <a class='btn flat-btn Xcolor-bg -_noArrow -item Xajax'><span>" + "<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"clipboard-check\" class=\"svg-inline--fa fa-clipboard-check fa-w-12\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 384 512\"><path fill=\"currentColor\" d=\"M336 64h-80c0-35.3-28.7-64-64-64s-64 28.7-64 64H48C21.5 64 0 85.5 0 112v352c0 26.5 21.5 48 48 48h288c26.5 0 48-21.5 48-48V112c0-26.5-21.5-48-48-48zM192 40c13.3 0 24 10.7 24 24s-10.7 24-24 24-24-10.7-24-24 10.7-24 24-24zm121.2 231.8l-143 141.8c-4.7 4.7-12.3 4.6-17-.1l-82.6-83.3c-4.7-4.7-4.6-12.3.1-17L99.1 285c4.7-4.7 12.3-4.6 17 .1l46 46.4 106-105.2c4.7-4.7 12.3-4.6 17 .1l28.2 28.4c4.7 4.8 4.6 12.3-.1 17z\"></path></svg>" + "</span></a>" : "")
                                                    + (Convert.ToInt32(_ArticleStructure_DR["Quiz__isShow"]) == 91 ? @"
                                                <a class='btn flat-btn Xcolor-bg -_noArrow -item Xajax -_Done'><span>" + "<svg aria-hidden=\"true\" focusable=\"false\" data-prefix=\"fas\" data-icon=\"check\" class=\"svg-inline--fa fa-check fa-w-16\" role=\"img\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 512 512\"><path fill=\"currentColor\" d=\"M173.898 439.404l-166.4-166.4c-9.997-9.997-9.997-26.206 0-36.204l36.203-36.204c9.997-9.998 26.207-9.998 36.204 0L192 312.69 432.095 72.596c9.997-9.997 26.207-9.997 36.204 0l36.203 36.204c9.997 9.997 9.997 26.206 0 36.204l-294.4 294.401c-9.998 9.997-26.207 9.997-36.204-.001z\"></path></svg>" + "</span></a>" : "") + @"

                                            </div>

                                                                                                            ";
                    }

                    str_retVal += @"
                                        </div>
                                    ";
                    str_retVal = str_retVal.Replace("[--HideQuiz--]", var_HideQuiz ? "style='display:none;'" : "");
                }
                #endregion
                break;
            default:
                #region xxxxx
                str_retVal += @"

                                ";
                #endregion
                break;
        }
        #endregion

        #region Vals
        if (!Basic.isNULL(_ArticleStructure_DR["Title"]))
        {
            str_retVal = str_retVal.Replace("<!--SectionHeader*", "")
                                    .Replace("*SectionHeader-->", "")
                                    .Replace("[--Title--]", _ArticleStructure_DR["Title"].ToString());
        }
        if (!Basic.isNULL(_ArticleStructure_DR["Description"]))
        {
            str_retVal = str_retVal .Replace("<!--SectionHeader*", "")
                                    .Replace("*SectionHeader-->", "")
                                    .Replace("[--Description--]", _ArticleStructure_DR["Description"].ToString());
        }
        #endregion

        return str_retVal;
    }
    public string ArticleStructureItems_HTML(object _ArticleID, object _StructureID, object _StructureType, DataTable _Category_Type)
    {
        string str_retVal;
        str_retVal = "";

        #region Data
        DataSet DS = ref_Basic.DBAcc.DataSetSel(
                Basic_SQL()
                +@"

                DECLARE @Article_ID bigint
                SET @Article_ID=" + Basic.secureInt(_ArticleID) + @"



                "
                + ArticleStructureItems_SQL(_StructureID, _ArticleID)
                +@"

                                                ");
        #endregion

        //xxxxxxxxx
        if (Basic.f_DS_isEmpty(DS))
            return str_retVal;
        //xxxxxxxxx

        foreach (DataRow DR in DS.Tables[0].Rows)
        {
            str_retVal += Basic_Common.HTMLvals  (
                                        Structure_itemHTML(_StructureType),
                                        DR,
                                        config_Lang_Symb,
                                        config_LTR
                                                );
   
        }
        
        return str_retVal;
    }
    public string Structure_itemHTML(object _StructureType)
    {
        string str_retVal;
        str_retVal = "";

        #region HTML
        switch (Convert.ToInt32(_StructureType))
        {
            case 1: //Free area
                #region xxxxxxxx
                str_retVal += @"

                            <!--Content*
                        [--Content--]
                            *Content-->

                        ";
                #endregion
                break;
            case 2: //Photo
                #region xxxxxxxx
                str_retVal += @"

                            <!--Image*
                        <div class='gallery-item -float  gallery-item-one -full'>
                            <div class='grid-item-holder hov_zoom'>
                                <img  src='[--Image__--]' alt=''>
                                <a href='[--Image__--]' class='box-media-zoom popup-image'><i class='fal fa-search'></i></a>
                            </div>
                            <div class='pr-bg'></div>
                        </div>
                            *Image-->
    
                                ";
                #endregion
                break;
            case 3: //Youtube 
                #region xxxxxxxx
                str_retVal += @"

                        <div class='gallery-item -float  gallery-item-one -full -video'>
                            <div class='grid-item-holder hov_zoom'>
                                    <!--Image*
                                <img src='[--Image__--]' alt=''>
                                    *Image-->
                                    <!--Link*
                                <a href='[--Link_URL_raw--]' class='box-media-zoom   popup-image'><i class='fal fa-play'></i></a>
                                    *Link-->
                            </div>
                            <div class='pr-bg'></div>
                        </div>

                                ";
                #endregion
                break;
            case 300000: //Youtube 
                #region xxxxxxxx
                str_retVal += @"

                        <div class='videoWrapper'>
                            <iframe width='560' height='349' src='[--Link_URL_raw--]' frameborder='0' allowfullscreen></iframe>
                        </div>



                            <!--Link*
                        <div class='gallery-item -float gallery-item-one -full'>
                            <div class='grid-item-holder hov_zoom'>
                                    <!--Image*
                                <img  src='[--Image__--]' alt=''>
                                    *Image-->
                                <a href='[--Link_URL_raw--]' class='box-media-zoom popup-image'><i class='fal fa-play'></i></a>
                            </div>
                            <div class='pr-bg'></div>
                        </div>
                            *Link-->

                                ";
                #endregion
                break;
            case 11: //Multi-carousel
                #region xxxxxxxx
                str_retVal += @"

                        <div class='swiper-slide hov_zoom'>
                                <!--Image*
                            <img width='800' height='560' src='[--Image__--]' class='attachment-shop_single size-shop_single wp-post-image' alt='' loading='lazy' srcset='[--Image__--] 800w, [--Image__--] 300w, [--Image__--] 768w' sizes='(max-width: 800px) 100vw, 800px' />
                                *Image-->
                            <a class='box-media-zoom image-popup' [--Link_URL--] [--Link_Target--]><i class='fal fa-search'></i></a>
                        </div> 
    
                                ";
                #endregion
                break;
            case 21: //Multi-list-Photos
                #region xxxxxxxx
                str_retVal += @"

                        <div class='gallery-item  Xgallery-item-one -float'>
                            <div class='grid-item-holder hov_zoom'>
                                    <!--Image*
                                <img src='[--Image__--]' alt=''>
                                    *Image-->
                                <div class='grid-det'>
                                        <!--Image*
                                    <a href='[--Image__--]' class='grid-media-zoom image-popup'><i class='far fa-search'></i></a>
                                        *Image-->
                                        <!--Description*
									<div class='grid-det_category'>
                                        <a [--Link_URL--] [--Link_Target--]>[--Description--]</a>
                                    </div>
                                        *Description-->
                                        <!--Title*
                                    <div class='grid-det-item'>
                                        <a class='grid-det_link'>
                                        <a [--Link_URL--] [--Link_Target--]>
                                            [--Title--]<i class='fal fa-long-arrow-right'></i>
                                        </a>
                                        </a>
                                    </div>
                                        *Title-->
                                </div>
                            </div>
                        </div>
    
                                ";
                #endregion
                break;
            case 31: //Multi-list-Details
                #region xxxxxxxx
                str_retVal += @"

                        <div class='gallery-item -float product type-product post-319 status-publish last instock product_cat-desserts product_cat-starter product_tag-main-dishes product_tag-starter has-post-thumbnail shipping-taxable purchasable product-type-simple'>
                        <div class='grid-item-holder hov_zoom'>
                                <!--Image*
                            <div class='grid-post-media fl-wrap'>
	                            <a href='[--Image__--]' class='box-media-zoom   image-popup'><i class='fal fa-search'></i></a>
		                        <a [--Link_URL--] [--Link_Target--] >
	                            <img width='800' height='560' src='[--Image__--]' class='attachment-woocommerce_thumbnail size-woocommerce_thumbnail' alt='' loading='lazy' srcset='[--Image__--] 800w, [--Image__--] 300w, [--Image__--] 768w' sizes='(max-width: 800px) 100vw, 800px' />	</a>
	                        </div>
                                *Image-->
	                        <div class='post-det fl-wrap'>
                                    <!--Title*
	                            <h3><a [--Link_URL--] [--Link_Target--]>[--Title--]</a></h3>
                                    *Title-->
                                    <!--Description*
		                        <p>[--Description--]</p>
                                    *Description-->
		                        <div class='grid-item_price'>	
	                                <span class='price'>
                                    <span class='woocommerce-Price-amount amount'>
                                    <bdi>
                                    <span class='woocommerce-Price-currencySymbol'>
                                            <!--From_OnAt*
                                        <table border=0 cellpadding=0 cellspacing=0>
                                        <tr>
                                        <td><i class='fa fa-calendar'></i></td>
                                        <td>&nbsp;</td>
                                        <td>[--From_On--]</td>
                                        </tr>
                                        </table>
                                            *From_OnAt-->
                                    </span>
                                    </bdi>
                                    </span>
                                    </span>	
                                        <!--//Link*
	                                <a [--Link_URL--] [--Link_Target--]  data-quantity='1' class='button product_type_simple add_to_cart_button ajax_add_to_cart add_cart' data-product_id='319' data-product_sku='' aria-label='[--Link_Txt--]' rel='nofollow'>[--Link_Txt--]</a>
                                        *//Link-->
	                            </div>	
                            </div>
                        </div>
                        </div>
    
                                ";
                #endregion
                break;
        }
        #endregion

        str_retVal = str_retVal.Replace("[--needPermission-requestLink--]", "../../Control/Article-Permission/?1=1" + (!Basic.isNULL(config_User_ID) ? "&UserID=" + config_User_ID.ToString() : "") + "&retURL=" + Server.UrlEncode(Request.RawUrl) + "&ArticleID=[--ArticleID--]")
                                .Replace("[--needPermission-hasCurrentLink--]", "../User-Content Permissions/");
            
        return str_retVal;
    }
    public string QuizItems_HTML(DataRow _ArticlesStructure_DR)
    {
        return null;

        //*********************************************

        DataSet DS;
        string str_retVal;
        str_retVal = "";


        if (Basic.bool_isTrue(_ArticlesStructure_DR["Quiz_isQuiz"]))
        {
            str_retVal += Quiz_HTML(_ArticlesStructure_DR["Quiz_ID"]);
            #region //Quiz
//            string[] arr_UserQuiz_Info = _ArticlesStructure_DR["UserQuiz__Info"].ToString().Split(new char[] { '|' });
//            if (arr_UserQuiz_Info.Length > 1)
//            {
//                str_retVal += @"
//
//                <table border=0 cellpadding=0 cellspacing=0 style='width:100%;'>
//                <tr>
//                <td>
//                            
//                <table class='-_info' border=0 cellpadding=0 cellspacing=0>
//                    <tr>
//                        <td><i class='-_icon'><svg aria-hidden='true' focusable='false' data-prefix='fas' data-icon='clock' class='svg-inline--fa fa-clock fa-w-16' role='img' xmlns='http://www.w3.org/2000/svg' viewBox='0 0 512 512'><path fill='currentColor' d='M256,8C119,8,8,119,8,256S119,504,256,504,504,393,504,256,393,8,256,8Zm92.49,313h0l-20,25a16,16,0,0,1-22.49,2.5h0l-67-49.72a40,40,0,0,1-15-31.23V112a16,16,0,0,1,16-16h32a16,16,0,0,1,16,16V256l58,42.5A16,16,0,0,1,348.49,321Z'></path></svg></i></td>
//                        <td><span class='-_Data'>" + Basic.f_Minutes_format_Time(arr_UserQuiz_Info[0]) + @"</span></td>
//                    </tr>
//                </table>
//                <table class='-_info' border=0 cellpadding=0 cellspacing=0>
//                    <tr>
//                        <td><i class='-_icon'><svg aria-hidden='true' focusable='false' data-prefix='fas' data-icon='clipboard-check' class='svg-inline--fa fa-clipboard-check fa-w-12' role='img' xmlns='http://www.w3.org/2000/svg' viewBox='0 0 384 512'><path fill='currentColor' d='M336 64h-80c0-35.3-28.7-64-64-64s-64 28.7-64 64H48C21.5 64 0 85.5 0 112v352c0 26.5 21.5 48 48 48h288c26.5 0 48-21.5 48-48V112c0-26.5-21.5-48-48-48zM192 40c13.3 0 24 10.7 24 24s-10.7 24-24 24-24-10.7-24-24 10.7-24 24-24zm121.2 231.8l-143 141.8c-4.7 4.7-12.3 4.6-17-.1l-82.6-83.3c-4.7-4.7-4.6-12.3.1-17L99.1 285c4.7-4.7 12.3-4.6 17 .1l46 46.4 106-105.2c4.7-4.7 12.3-4.6 17 .1l28.2 28.4c4.7 4.8 4.6 12.3-.1 17z'></path></svg></i></td>
//                        <td><span class='-_Data'>" + Convert.ToDouble(arr_UserQuiz_Info[1]).ToString() + @"%</span></td>
//                    </tr>
//                </table>
//                <table class='-_info' border=0 cellpadding=0 cellspacing=0>
//                    <tr>
//                        <td><i class='-_icon'><svg aria-hidden='true' focusable='false' data-prefix='fas' data-icon='sync-alt' class='svg-inline--fa fa-sync-alt fa-w-16' role='img' xmlns='http://www.w3.org/2000/svg' viewBox='0 0 512 512'><path fill='currentColor' d='M370.72 133.28C339.458 104.008 298.888 87.962 255.848 88c-77.458.068-144.328 53.178-162.791 126.85-1.344 5.363-6.122 9.15-11.651 9.15H24.103c-7.498 0-13.194-6.807-11.807-14.176C33.933 94.924 134.813 8 256 8c66.448 0 126.791 26.136 171.315 68.685L463.03 40.97C478.149 25.851 504 36.559 504 57.941V192c0 13.255-10.745 24-24 24H345.941c-21.382 0-32.09-25.851-16.971-40.971l41.75-41.749zM32 296h134.059c21.382 0 32.09 25.851 16.971 40.971l-41.75 41.75c31.262 29.273 71.835 45.319 114.876 45.28 77.418-.07 144.315-53.144 162.787-126.849 1.344-5.363 6.122-9.15 11.651-9.15h57.304c7.498 0 13.194 6.807 11.807 14.176C478.067 417.076 377.187 504 256 504c-66.448 0-126.791-26.136-171.315-68.685L48.97 471.03C33.851 486.149 8 475.441 8 454.059V320c0-13.255 10.745-24 24-24z'></path></svg></i></td>
//                        <td><span class='-_Data'><small>" + (Convert.ToDouble(arr_UserQuiz_Info[6])).ToString() + @"/</small>" + (Convert.ToDouble(arr_UserQuiz_Info[4]) + Convert.ToDouble(arr_UserQuiz_Info[5])).ToString() + @"</span></td>
//                    </tr>
//                </table>
//
//                </td>
//                </tr>
//                <tr>
//                <td>
//
//                            ";

//                if (!string.IsNullOrEmpty(arr_UserQuiz_Info[3]))
//                {
//                    arr_UserQuiz_Info = arr_UserQuiz_Info[3].Split(new char[] { '¶' });
//                    foreach (string str in arr_UserQuiz_Info)
//                    {

//                        str_retVal += @"
//                                                        
//                <table class='-_info' border=0 cellpadding=0 cellspacing=0>
//                    <tr>
//                        <td><i class='-_icon'>" + str.Split(new char[] { '§' })[1] + @"</i></td>
//                        <td><span class='-_Data'>" + str.Split(new char[] { '§' })[2] + @"</span></td>
//                    </tr>
//                </table>
//
//                                    ";
//                    }
//                }

//                str_retVal += @"
//
//                </td>
//                </tr>
//                </table>
//
//
//                            ";
//            }
            #endregion
        }
        else
        {
            #region Enquiry
            DS = ref_Basic.DBAcc.DataSetSel(@"

                    DECLARE @Quiz_ID bigint
                    SET @Quiz_ID = " + Basic.secureInt(_ArticlesStructure_DR["Quiz_ID"]) + @"

                    DECLARE @Lang_ID bigint
                    SET @Lang_ID = "+config_Lang_ID.ToString()+ @"


                    SELECT      [ID]
                                ,dbo.[f_Questions_Title]([ID],@Lang_ID) as [Title]
                                ,[Type_ID]
                                ,[Mark]
                                ,[isRequired]
                    FROM        [dbo].[Questions]
                    WHERE       [isActive]=1 and 
                                [Quiz_ID]=@Quiz_ID
                    ORDER BY    [Order] asc




                    SELECT      [ID]
                                ,[Question_ID]
                                ,dbo.[f_QuestionsOptions_Title]([ID],@Lang_ID) as [Title]
                    FROM        [dbo].[Questions_Options]
                    WHERE       [isActive]=1 and 
                                [Question_ID] in (  SELECT  [ID]
                                                    FROM    [dbo].[Questions]
                                                    WHERE   [isActive]=1 and 
                                                            [Quiz_ID]=@Quiz_ID  )
                    ORDER BY    [Order] asc


                                            ");
            foreach (DataRow DR in DS.Tables[0].Rows)
            {
                str_retVal += @"

                <!-- Form Group -->
                <div class='form-group col-lg-<!--ColW--> col-md-6 col-sm-12'>
                    <label>[--Title--]</label>
                    <!--Control-->
                </div>

                                    ";
                switch (Convert.ToInt32(DR["Type_ID"]))
                {
                    case 1: //Selections
                        str_retVal = str_retVal.Replace("<!--ColW-->", "4");
                        str_retVal = str_retVal.Replace("<!--Control-->", "<select class='custom-select-box' name='[--Name--]' <!--required--> ><option value>---</option><!--Options<!--ID-->--></select>");
                        break;
                    case 2: //Text
                        str_retVal = str_retVal.Replace("<!--ColW-->", "4");
                        str_retVal = str_retVal.Replace("<!--Control-->", "<input type='text' name='[--Name--]' placeholder='[--Title--]' <!--required--> />");
                        break;
                    case 3: //Rich Content
                        str_retVal = str_retVal.Replace("<!--ColW-->", "12");
                        str_retVal = str_retVal.Replace("<!--Control-->", "<textarea name='[--Name--]' placeholder='[--Title--]' <!--required--> class='-autosize'></textarea>");
                        break;
                    case 4: //File
                        str_retVal = str_retVal.Replace("<!--ColW-->", "4");
                        str_retVal = str_retVal.Replace("<!--Control-->", "<input type='file' name='[--Name--]' placeholder='[--Title--]' <!--required--> />");
                        break;
                }

                str_retVal = str_retVal.Replace("[--Name--]", "question<!--ID-->")
                                            .Replace("<!--ID-->", DR["ID"].ToString())
                                            .Replace("[--Title--]", DR["Title"].ToString())
                                            .Replace("<!--required-->", Basic.bool_isTrue(DR["isRequired"]) ? "required" : "");
            }

            #region Options
            if (!Basic.f_DS_isEmpty(DS, 1))
            {
                foreach (DataRow DR in DS.Tables[1].Rows)
                {
                    str_retVal = str_retVal.Replace(  "<!--Options" + DR["Question_ID"].ToString() + "-->", 
                                                            "<option value='" + DR["ID"].ToString() + "'>" + DR["Title"].ToString() + "</option>"
                                                                + "<!--Options" + DR["Question_ID"].ToString() + "-->");
                }
            }
            #endregion

            #endregion
        }

        return str_retVal;
    }
    public string Quiz_HTML(object _QuizID)
    {
        DataSet DS;
        string str_SQL = "";
        string str_retVal = "";
        string str_retVal_sub="";


        str_SQL = 
            Basic_SQL()
            +@"

            DECLARE @Quiz_ID bigint
            SET @Quiz_ID = " + Basic.secureInt(_QuizID) + @"






            DECLARE @Result as bigint
            DECLARE @UsersQuizzes_ID_curr as bigint
            DECLARE @Quizzes__userState as int






            SET @Quizzes__userState = dbo.[f_Quizzes__isShow](      @Quiz_ID
                                                                    ,@User__ID
                                                                    ,@User__MembershipType_ID
                                                                    ,@User__OnAt
                                                                    ,NULL                       )



            IF(@Quizzes__userState is NULL)
            BEGIN

                SET @UsersQuizzes_ID_curr=dbo.[f_UsersQuizzes__User_currID](    NULL
                                                                                ,@User__ID
                                                                                ,@User__MembershipType_ID   ) 


                IF( @UsersQuizzes_ID_curr is not NULL and 
                    dbo.[f_UsersQuizzes_QuizID](@UsersQuizzes_ID_curr)<>@Quiz_ID    )
                BEGIN

                    return

                END

            END







            SELECT @Quizzes__userState


            IF(@Quizzes__userState=0)
            BEGIN

                return

            END



            IF(@Quizzes__userState is not NULL)
            BEGIN

                EXECUTE dbo.[sp_UsersQuizzes_Curr__Get-Add]     @Quiz_ID
                                                                ,@User__ID
                                                                ,@User__MembershipType_ID
                                                                ,@User__OnAt
                                                                ,NULL
                SET @UsersQuizzes_ID_curr=dbo.[f_UsersQuizzes__User_currID](    NULL
                                                                                ,@User__ID
                                                                                ,@User__MembershipType_ID   ) 

            END
            ELSE
            BEGIN

                SELECT NULL

            END




            SELECT      [ID]
                        ,dbo.[f_Questions_Title](   [ID]
                                                    ,@Lang_ID   ) as [Title]
                        ,dbo.[f_Questions_Description](     [ID]
                                                            ,@Lang_ID   ) as [Description]
                        ,[Type_ID]
                        ,[Mark]
                        ,[isRequired]
                        ,dbo.[f_Question_Options__SUM]( [ID]
                                                        ,@Lang_ID
                                                        ,999        ) as [Options]
            FROM        [dbo].[Questions]
            WHERE       [isActive]=1 and 
                        [Quiz_ID]=@Quiz_ID and 
                        [ID] in (   SELECT  [Question_ID]
                                    FROM    [dbo].[Users-Quizzes-Questions]
                                    WHERE   [UserQuizz_ID]=@UsersQuizzes_ID_curr     )
            ORDER BY    [Order] asc








            SELECT      [UserQuiz_ID]
                        ,[QuestionOption_ID]
                        ,[Answer]
                        ,[Mark]
                        ,dbo.[f_Questions_TypeID](
                                dbo.[f_QuestionsOptions_QuestionID]( [QuestionOption_ID] )
                                                 ) as [Type_ID]
            FROM        [dbo].[UsersQuizzes_Answers]
            WHERE       [UserQuiz_ID]=@UsersQuizzes_ID_curr







            SELECT  @UsersQuizzes_ID_curr




            SELECT  *
                    ,CASE
                        WHEN [AnsweringPeriod] is not NULL THEN [AnsweringPeriod]-DATEDIFF(MINUTE,[OnAt],GETDATE())
                        ELSE NULL
                        END as [RemainingTime]
            FROM    (
                        SELECT  [ID]
                                ,[User_ID]
                                ,[Quiz_ID]
                                ,[OnAt]
                                ,[Duration]
                                ,[Status]
                                ,[isPassed]
                                ,[isLocked]
                                ,dbo.[f_QuizzesMembershipsTypes__AnsweringPeriod](  [Quiz_ID]
                                                                                    ,@User__MembershipType_ID    ) as [AnsweringPeriod]
                        FROM    [dbo].[Users-Quizzes]
                        WHERE   [ID]=@UsersQuizzes_ID_curr
                    ) AS [_]


                                        ";

        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        //xxxxxxxxxxxxxxx
        if( 
            Basic.f_DS_isEmpty(DS) 
            || 
            (   
                !Basic.f_DS_isEmpty(DS,0) 
                && !Convert.ToBoolean(DS.Tables[0].Rows[0][0])  
            ) 
            || 
            (   
                !Basic.f_DS_isEmpty(DS,5) &&
                !Basic.isNULL(DS.Tables[5].Rows[0]["RemainingTime"]) &&
                Convert.ToDouble(DS.Tables[5].Rows[0]["RemainingTime"]) <= 0   
            )     
          )
        {
            /*Response.Redirect(Basic.f_URL_removeParam(Request.RawUrl,"QuizID"));*/
            return "";
        }
        //xxxxxxxxxxxxxxx





        string str_UsersQuizzes_ID_curr = DS.Tables[4].Rows[0][0].ToString();




        str_retVal += @"
            
                <form id='QuizForm_" + str_UsersQuizzes_ID_curr + @"' action='../../Control/Quiz/Submit1/Default.aspx' method='post' enctype='multipart/form-data' class='add-comment custom-form'>
                <div class='row'>
                                    

                    <!--+Items-->
                                    
                                    
                </div>
                <button class='btn flat-btn color-bg'><span>صحح الأسئلة</span></button>
                <!--<a onclick='Quiz_Done([--UsersQuizzes_ID--]);' class='theme-btn btn-style-one -_OK'><i class='-icon'><svg aria-hidden='true' focusable='false' data-prefix='fas' data-icon='check' class='svg-inline--fa fa-check fa-w-16' role='img' xmlns='http://www.w3.org/2000/svg' viewBox='0 0 512 512'><path fill='currentColor' d='M173.898 439.404l-166.4-166.4c-9.997-9.997-9.997-26.206 0-36.204l36.203-36.204c9.997-9.998 26.207-9.998 36.204 0L192 312.69 432.095 72.596c9.997-9.997 26.207-9.997 36.204 0l36.203 36.204c9.997 9.997 9.997 26.206 0 36.204l-294.4 294.401c-9.998 9.997-26.207 9.997-36.204-.001z'></path></svg></i></a>-->
                <p class='form-submit'>
                    <input name='UserQuiz_ID' value='[--UsersQuizzes_ID--]' type='hidden'>
                    <input name='currURL' value='" + Request.RawUrl + @"' type='hidden'>
                </p>
                </form>	

                        ";






        foreach (DataRow DR in DS.Tables[2].Rows)
        {
            str_retVal_sub += @"

                <!-- Form Group -->
                <div class='col-md-6'>
                    <label>[--Title--]</label>
                </div>
                <div class='col-md-6'>
                    <!--Control-->
                </div>

		        <div class='clearfix'></div>

                <div class='section-separator fl-wrap sp2'><span></span></div>

		        <div class='clearfix'></div>

                                ";
            switch (Convert.ToInt32(DR["Type_ID"]))
            {
                case 1: //Selections
                    str_retVal_sub = str_retVal_sub.Replace("<!--ColW-->", "6");
                    str_retVal_sub = str_retVal_sub.Replace("<!--Control-->", "<!--Options[--ID--]-->");
                    break;
                case 2: //Text
                    str_retVal_sub = str_retVal_sub.Replace("<!--ColW-->", "6");
                    str_retVal_sub = str_retVal_sub.Replace("<!--Control-->", "<input type='text' name='[--Name--]' placeholder='[--Title--]' [--required--] <!--Options[--ID--]--> />");
                    break;
                case 3: //Rich Content
                    str_retVal_sub = str_retVal_sub.Replace("<!--ColW-->", "12");
                    str_retVal_sub = str_retVal_sub.Replace("<!--Control-->", "<textarea name='[--Name--]' placeholder='[--Title--]' [--required--] class='-autosize'><!--Options[--ID--]--></textarea>");
                    break;
                case 4: //File
                    str_retVal_sub = str_retVal_sub.Replace("<!--ColW-->", "6");
                    str_retVal_sub = str_retVal_sub.Replace("<!--Control-->", "<!--Options[--ID--]--><input type='file' name='[--Name--]' placeholder='[--Title--]' [--required--] />");
                    break;
            }

            str_retVal_sub = str_retVal_sub.Replace("[--ID--]", DR["ID"].ToString());

            if (!Basic.isNULL(DR["Options"]))
            {
                switch (Convert.ToInt32(DR["Type_ID"]))
                {
                    case 1: //Selections
                        foreach (string str in DR["Options"].ToString().Split(new char[] { '¶' }))
                        {
                            str_retVal_sub = str_retVal_sub.Replace("<!--Options" + DR["ID"].ToString() + "-->",
                                                        @"
                                                            <label class='radioBtn-container'>[--Option_Title--]
                                                              <input type='radio' id='QuestionOption[--Option_ID--]' name='[--Name--]' [--Option_Answer_[--Option_ID--]--]>
                                                              <span class='checkmark'></span>
                                                            </label>
                                                        " + "<!--Options" + DR["ID"].ToString() + "-->");
                            str_retVal_sub = str_retVal_sub .Replace("[--Option_ID--]", str.Split(new char[] { '§' })[0])
                                                            .Replace("[--Option_Title--]", str.Split(new char[] { '§' })[2]);
                        }

                        break;
                    case 2: //Text
                        str_retVal_sub = str_retVal_sub.Replace("<!--Options" + DR["ID"].ToString() + "-->", "[--Option_Answer_[--Option_ID--]--]");
                        str_retVal_sub = str_retVal_sub.Replace("[--Option_ID--]", DR["Options"].ToString().Split(new char[] { '§' })[0]);
                        break;
                    case 3: //Rich Content
                        str_retVal_sub = str_retVal_sub.Replace("<!--Options" + DR["ID"].ToString() + "-->", "<!--Option_Answer_[--Option_ID--]-->");
                        str_retVal_sub = str_retVal_sub.Replace("[--Option_ID--]", DR["Options"].ToString().Split(new char[] { '§' })[0]);
                        break;
                    case 4: //File
                        str_retVal_sub = str_retVal_sub.Replace("<!--Options" + DR["ID"].ToString() + "-->", "<!--Option_Answer_[--Option_ID--]-->");
                        str_retVal_sub = str_retVal_sub.Replace("[--Option_ID--]", DR["Options"].ToString().Split(new char[] { '§' })[0]);
                        break;
                }
            }

            str_retVal_sub = str_retVal_sub .Replace("[--Name--]", "question[--questionID--]")
                                            .Replace("[--questionID--]", DR["ID"].ToString())
                                            .Replace("[--Title--]", DR["Title"].ToString())
                                            .Replace("[--required--]", Basic.bool_isTrue(DR["isRequired"]) ? "required" : "");
        }

        #region Options
        if (!Basic.f_DS_isEmpty(DS, 3))
        {
            foreach (DataRow DR in DS.Tables[3].Rows)
            {
                switch (Convert.ToInt32(DR["Type_ID"]))
                {
                    case 1: //Selections
                        str_retVal_sub = str_retVal_sub.Replace("[--Option_Answer_" + DR["QuestionOption_ID"].ToString() + "--]", "checked=checked");
                        break;
                    case 2: //Text
                        str_retVal_sub = str_retVal_sub.Replace("[--Option_Answer_" + DR["QuestionOption_ID"].ToString() + "--]", "value='" + DR["Answer"].ToString() + "'");
                        break;
                    case 3: //Rich Content
                        str_retVal_sub = str_retVal_sub.Replace("<!--Option_Answer_" + DR["QuestionOption_ID"].ToString() + "-->", DR["Answer"].ToString());
                        break;
                    case 4: //File
                        str_retVal_sub = str_retVal_sub.Replace("<!--Option_Answer_" + DR["QuestionOption_ID"].ToString() + "-->", "<a href='/Files/Users/" + config_User_ID.ToString() + "/Quizzes-Answers/" + DR["UserQuiz_ID"].ToString() + "-" + DR["QuestionOption_ID"].ToString() + "/_." + DR["Answer"].ToString() + @"' target=_blank><i class='-icon'><svg aria-hidden='true' focusable='false' data-prefix='fas' data-icon='paperclip' class='svg-inline--fa fa-paperclip fa-w-14' role='img' xmlns='http://www.w3.org/2000/svg' viewBox='0 0 448 512'><path fill='currentColor' d='M43.246 466.142c-58.43-60.289-57.341-157.511 1.386-217.581L254.392 34c44.316-45.332 116.351-45.336 160.671 0 43.89 44.894 43.943 117.329 0 162.276L232.214 383.128c-29.855 30.537-78.633 30.111-107.982-.998-28.275-29.97-27.368-77.473 1.452-106.953l143.743-146.835c6.182-6.314 16.312-6.422 22.626-.241l22.861 22.379c6.315 6.182 6.422 16.312.241 22.626L171.427 319.927c-4.932 5.045-5.236 13.428-.648 18.292 4.372 4.634 11.245 4.711 15.688.165l182.849-186.851c19.613-20.062 19.613-52.725-.011-72.798-19.189-19.627-49.957-19.637-69.154 0L90.39 293.295c-34.763 35.56-35.299 93.12-1.191 128.313 34.01 35.093 88.985 35.137 123.058.286l172.06-175.999c6.177-6.319 16.307-6.433 22.626-.256l22.877 22.364c6.319 6.177 6.434 16.307.256 22.626l-172.06 175.998c-59.576 60.938-155.943 60.216-214.77-.485z'></path></svg></i></a> ");
                        break;
                }
            }
        }
        #endregion

        #region Remove Flags
        foreach (DataRow DR in DS.Tables[2].Rows)
        {
            switch (Convert.ToInt32(DR["Type_ID"]))
            {
                case 1: //Selections
                    foreach (string str in DR["Options"].ToString().Split(new char[] { '¶' }))
                    {
                        str_retVal_sub = str_retVal_sub.Replace("[--Option_Answer_"+str.Split(new char[] { '§' })[0]+"--]", "");
                    }
                    break;
                case 2: //Text
                    str_retVal_sub = str_retVal_sub.Replace("[--Option_Answer_" + DR["Options"].ToString().Split(new char[] { '§' })[0] + "--]", "");
                    break;
                case 3: //Rich Content
                    str_retVal_sub = str_retVal_sub.Replace("<!--Option_Answer_" + DR["Options"].ToString().Split(new char[] { '§' })[0] + "-->", "");
                    break;
                case 4: //File
                    str_retVal_sub = str_retVal_sub.Replace("<!--Option_Answer_" + DR["Options"].ToString().Split(new char[] { '§' })[0] + "-->", "");
                    break;
            }
        }
        #endregion

        str_retVal = str_retVal.Replace("<!--+Items-->", str_retVal_sub);
        str_retVal = str_retVal.Replace("[--UsersQuizzes_ID--]", str_UsersQuizzes_ID_curr);

        return str_retVal;
    }

}

