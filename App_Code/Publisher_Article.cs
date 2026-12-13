using System;
using System.Data;
using System.Collections.Generic;

using System.Web;

/// <summary>
/// Summary description for BASE_Page
/// </summary>
public class Publisher_Article
{
    Basic ref_Basic = new Basic();
    public string ival_TitleNav = null;
    public string ival_Banner = null;
    public string ival_Content = null;
    public DataRow DR_Article = null;
    public string config_ArticlesStructure_xcld = null;

    protected object config_LangID;
    protected object config_ArticleID;
    protected object config_MembershipsTypeID;
    protected object config_LangSymb;
    protected object config_LTR;

    public Publisher_Article()
    {
    }

    public void Load(object _LangID, object _MembershipsTypeID, object _LangSymb, object _LTR, object _ArticleID)
    {
        config_LangID = _LangID;
        config_MembershipsTypeID = _MembershipsTypeID;
        config_LangSymb = _LangSymb;
        config_LTR = _LTR;
        config_ArticleID = _ArticleID;

        //----------------------------------

        ival_TitleNav = TitleNav();
        ival_Content = Article_HTML(config_ArticleID);
    }

    public string TitleNav()
    {
        string var_RET = "";
        string str_Title = "";
        string str_Nav = "";


        //----------------------
        

        DataSet DS;

        DS = ref_Basic.DBAcc.DataSetSel(@"

                SELECT  dbo.[f_Published_HTML]( 
                                    31
                                    ," + Basic.secureInt(config_ArticleID) + @"
                                    ," + Basic.secureInt(config_LangID) + @"
                                    ," + (!Basic.isNULL(config_MembershipsTypeID) ? Basic.secureInt(config_MembershipsTypeID) : "0") + @"
                                    ,dbo.[OnAt-Now]()       
                                                )

                                        ");

        if (!Basic.f_DS_isEmpty(DS))
        {
            return DS.Tables[0].Rows[0][0].ToString();
        }

        //xxxxxxxxxxxxxxxxxxxxxxxx

        DS = ref_Basic.DBAcc.DataSetSel(@"

                    DECLARE @Lang_ID as bigint
                    SET @Lang_ID = " + Basic.secureInt(config_LangID) + @"

                    DECLARE @Article_ID as bigint
                    SET @Article_ID = " + (!Basic.isNULL(config_ArticleID) ? Basic.secureInt(config_ArticleID) : "NULL") + @"

                    DECLARE @Category_ID as bigint
                    SET @Category_ID = NULL


                    IF(@Category_ID is NULL)
                    BEGIN

                        SET @Category_ID=dbo.[f_Articles__CategoryID](  @Article_ID
                                                                        ,NULL
                                                                        ,NULL
                                                                        ,0
                                                                        ,999            )

                    END




                    SELECT dbo.[f_Categories_FullName](@Category_ID,@Lang_ID)

                    SELECT dbo.[f_Articles_FullTitle](@Article_ID,@Lang_ID)

                                        ");

        if (!Basic.isNULL(DS.Tables[0].Rows[0][0]))
        {
            foreach (string str in DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }))
            {
                str_Nav += @"<li><a>" + str + "</a></li>";
            }
            str_Title=DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' })[DS.Tables[0].Rows[0][0].ToString().Split(new char[] { '|' }).Length-1];
        }

        if (!Basic.isNULL(DS.Tables[1].Rows[0][0]))
        {
            foreach (string str in DS.Tables[1].Rows[0][0].ToString().Split(new char[] { '|' }))
            {
                str_Nav += @"<li><a>" + str + "</a></li>";
            }
            str_Title=DS.Tables[1].Rows[0][0].ToString().Split(new char[] { '|' })[DS.Tables[1].Rows[0][0].ToString().Split(new char[] { '|' }).Length-1];
        }

        //--------------------------

        var_RET=@"

                    <section class='page-title'>
                        <div class='auto-container'>
                            <div class='inner-container clearfix'>
                                <h1>" + str_Title + @"</h1>
                                <ul class='bread-crumb clearfix'>
                                    <li><a href='../'><i class='-_icon -_Home'><svg aria-hidden='true' focusable='false' data-prefix='fas' data-icon='home' class='svg-inline--fa fa-home fa-w-18' role='img' xmlns='http://www.w3.org/2000/svg' viewBox='0 0 576 512'><path fill='currentColor' d='M280.37 148.26L96 300.11V464a16 16 0 0 0 16 16l112.06-.29a16 16 0 0 0 15.92-16V368a16 16 0 0 1 16-16h64a16 16 0 0 1 16 16v95.64a16 16 0 0 0 16 16.05L464 480a16 16 0 0 0 16-16V300L295.67 148.26a12.19 12.19 0 0 0-15.3 0zM571.6 251.47L488 182.56V44.05a12 12 0 0 0-12-12h-56a12 12 0 0 0-12 12v72.61L318.47 43a48 48 0 0 0-61 0L4.34 251.47a12 12 0 0 0-1.6 16.9l25.5 31A12 12 0 0 0 45.15 301l235.22-193.74a12.19 12.19 0 0 1 15.3 0L530.9 301a12 12 0 0 0 16.9-1.6l25.5-31a12 12 0 0 0-1.7-16.93z'></path></svg></i></a></li>
                                    " + str_Nav + @"
                                </ul>
                            </div>
                        </div>
                    </section>

                ";


        ref_Basic.DBAcc.CommandExc(@"


            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + (!Basic.isNULL(config_LangID) ? Basic.secureInt(config_LangID) : "NULL") + @"

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(config_MembershipsTypeID) ? Basic.secureInt(config_MembershipsTypeID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()


            DELETE 
            FROM    [dbo].[Published_HTML]
            WHERE   [rel_Type]=31 and 
                    [Lang_ID]=" + Basic.secureInt(config_LangID) + @" and 
                    [rel_ID]=" + Basic.secureInt(config_ArticleID)
                        + (!Basic.isNULL(config_MembershipsTypeID) ? @" and 
                    [MembershipsType_ID]=" + Basic.secureInt(config_MembershipsTypeID) : @" and 
                    [MembershipsType_ID]=0") + @"



            INSERT INTO [dbo].[Published_HTML]
                ([rel_Type]
                ,[rel_ID]
                ,[Lang_ID]
                ,[MembershipsType_ID]
                ,[ExpirationOnAt]
                ,[HTML])
            VALUES
                (31
                ," + (!Basic.isNULL(config_ArticleID) ? Basic.secureInt(config_ArticleID) : "0") + @"
                ," + Basic.secureInt(config_LangID) + @"
                ," + (!Basic.isNULL(config_MembershipsTypeID) ? Basic.secureInt(config_MembershipsTypeID) : "0") + @"
                ,dbo.[DateTime_NtoMax](NULL)
                ,N'" + Basic.secureStr(var_RET) + @"')


                                    ");



        ref_Basic.DBAcc.CommandExc(@"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + (!Basic.isNULL(config_LangID) ? Basic.secureInt(config_LangID) : "NULL") + @"

            DECLARE @User_ID bigint
            SET @User_ID=NULL

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(config_MembershipsTypeID) ? Basic.secureInt(config_MembershipsTypeID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()


            DELETE 
            FROM    [dbo].[Published_HTML]
            WHERE   [rel_Type]=31 and 
                    [Lang_ID]=" + Basic.secureInt(config_LangID) + @" and 
                    [rel_ID]=" + Basic.secureInt(config_ArticleID)
                        + (!Basic.isNULL(config_MembershipsTypeID) ? @" and 
                    [MembershipsType_ID]=" + Basic.secureInt(config_MembershipsTypeID) : @" and 
                    [MembershipsType_ID]=0") + @"




            INSERT INTO [dbo].[Published_HTML]
                ([rel_Type]
                ,[rel_ID]
                ,[Lang_ID]
                ,[MembershipsType_ID]
                ,[ExpirationOnAt]
                ,[HTML])
            VALUES
                (31
                ," + Basic.secureInt(config_ArticleID) + @"
                ," + Basic.secureInt(config_LangID) + @"
                ," + (!Basic.isNULL(config_MembershipsTypeID) ? Basic.secureInt(config_MembershipsTypeID) : "0") + @"
                ,dbo.[DateTime_NtoMax](NULL)
                ,N'" + Basic.secureStr(var_RET) + @"')

                                    ");


        return var_RET;
    }

    public string Articles(object _ParentID, object _sectionClass)
    {
        string str_SQL = "";
        string str_retVal = "";

        //xxxxxxxxxxxxxxxxxxxxxxxxx
        if(Basic.isNULL(_ParentID))
            return str_retVal;
        //xxxxxxxxxxxxxxxxxxxxxxxxx

        //---------------------------------------------

        DataSet DS;
        str_SQL = @"

                DECLARE @Lang_ID bigint
                SET @Lang_ID=" + Basic.secureInt(config_LangID) + @"

                DECLARE @User_ID bigint
                SET @User_ID=NULL

                DECLARE @User_MembershipType_ID bigint
                SET @User_MembershipType_ID=" + (!Basic.isNULL(config_MembershipsTypeID) ? Basic.secureInt(config_MembershipsTypeID) : "NULL") + @"

                DECLARE @User_OnAt smalldatetime
                SET @User_OnAt=dbo.[OnAt-Now]()




                DECLARE @Parent_ID bigint
                SET @Parent_ID = " + (!Basic.isNULL(_ParentID) ? Basic.secureInt(_ParentID) : "NULL") + @"


                DECLARE @Category_ID bigint
                SET @Category_ID=dbo.[f_Articles__CategoryID](   @Parent_ID
                                                                ,NULL
                                                                ,NULL
                                                                ,0
                                                                ,999        )


                DECLARE @Categories__ListStructureTypeID int
                SET @Categories__ListStructureTypeID = dbo.[f_Categories__ListStructureTypeID](     @Category_ID
                                                                                                    ,NULL
                                                                                                    ,NULL
                                                                                                    ,0
                                                                                                    ,999            )





                SET @Categories__ListStructureTypeID =  CASE
                                                            WHEN @Categories__ListStructureTypeID is NULL THEN 27
                                                            ELSE @Categories__ListStructureTypeID
                                                            END


            





                
                DECLARE @Categories__ListIconSVG varchar(max)
                SET @Categories__ListIconSVG = dbo.[f_CategoriesTypes_ListIconSVG]  (   
                                                            dbo.[f_Categories__TypeID]  (   
                                                                    @Category_ID
                                                                    ,NULL
                                                                    ,NULL
                                                                    ,0
                                                                    ,999
                                                                                        )
                                                                                    )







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
                                END as [Category_FullName],
                            @Categories__ListStructureTypeID as [ListStructureTypeID],
                            @Categories__ListIconSVG as [ListIcon_SVG]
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
                                                                                ,999
                                                                                ,999
                                                                                ,NULL
                                                                                ,NULL                       ) as [__isShow]
                                            FROM    [dbo].[Articles]
                                            WHERE   1=1 "
                                                        + (!Basic.isNULL(_ParentID) ? @" and 
                                                    [Parent_ID]=" + Basic.secureInt(_ParentID) : "") + @"
                                        ) AS [_]
                                WHERE   [__isShow]>-10
                            ) AS [_]
                ORDER BY    [preOrder] desc,
                            (([Shows]*1000)/dbo.[int_Nto1]([Weight])) * [preOrder] asc,
                            (([Clicks]*1000)/dbo.[int_Nto1]([Weight])) * [preOrder] asc,
                            [Order] asc

















                SELECT CASE
                            WHEN @Categories__ListStructureTypeID is NULL THEN 27
                            ELSE @Categories__ListStructureTypeID
                            END


                                        ";
        //Response.Write(str_SQL); Response.End();
        DS = ref_Basic.DBAcc.DataSetSel(str_SQL);
        
        //---------------------------------------------

        if (!Basic.f_DS_isEmpty(DS))
        {
            if (DS.Tables[0].Rows.Count == 1)
            {
                //Response.Redirect("../?ArticleID=" + DS.Tables[0].Rows[0]["ID"].ToString());
            }

            //-----------------------------

            str_retVal = Articles_ListType(DS.Tables[0], _sectionClass);
        }

        return str_retVal;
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
            str_retVal += Basic_Common.HTMLvals(Structure_itemHTML(DR["ListStructureTypeID"]), DR,config_LangSymb, config_LTR);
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
                SET @Lang_ID=" + Basic.secureInt(config_LangID) + @"

                DECLARE @User_ID bigint
                SET @User_ID=NULL

                DECLARE @User_MembershipType_ID bigint
                SET @User_MembershipType_ID=" + (!Basic.isNULL(config_MembershipsTypeID) ? Basic.secureInt(config_MembershipsTypeID) : "NULL") + @"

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
    public string ArticleStructure_SQL(object _ArticleID, object _TopCount, object _Type_IDs)
    {
        return @"

                SELECT      "+(_TopCount!=null?"top "+_TopCount.ToString():"")+ @"
                            *,
                            [ID] as [ArticleStructure_ID],
                            [Article_ID]
                FROM        (
                                SELECT  *
                                FROM    (
                                            SELECT  [ID]
                                                    ,dbo.[f_ArticlesStructure_Title]([ID],@Lang_ID) as [Title]
                                                    ,dbo.[f_ArticlesStructure_Description]([ID],@Lang_ID) as [Description]
                                                    ,[Type_ID]
                                                    ,[Image_ext]
                                                    ,[BackColor]
                                                    ,[ForeColor]
                                                    ,[From_OnAt]
                                                    ,[To_OnAt]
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
                                                        WHERE   [Article_ID]=" + Basic.secureInt(_ArticleID)
                                                                    + (_Type_IDs!=null?@" and 
                                                                [Type_ID] in ("+_Type_IDs.ToString()+")" : "")
                                                                    + (!string.IsNullOrEmpty(config_ArticlesStructure_xcld) ? @" and 
                                                                [ID] not in (" + config_ArticlesStructure_xcld + ")" : "") + @" 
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

    public string Article_HTML(object _ArticleID)
    {
        string var_RET = "";

        var_RET = ArticleStructure_HTML(_ArticleID)
                    + Articles(_ArticleID, "-relatedArticles");



        ref_Basic.DBAcc.CommandExc(@"

            DECLARE @Lang_ID bigint
            SET @Lang_ID=" + (!Basic.isNULL(config_LangID) ? Basic.secureInt(config_LangID) : "NULL") + @"

            DECLARE @User_ID bigint
            SET @User_ID=NULL

            DECLARE @User_MembershipType_ID bigint
            SET @User_MembershipType_ID=" + (!Basic.isNULL(config_MembershipsTypeID) ? Basic.secureInt(config_MembershipsTypeID) : "NULL") + @"

            DECLARE @User_OnAt smalldatetime
            SET @User_OnAt=dbo.[OnAt-Now]()


            DELETE 
            FROM    [dbo].[Published_HTML]
            WHERE   [rel_Type]=33 and 
                    [Lang_ID]=" + Basic.secureInt(config_LangID) + @" and 
                    [rel_ID]=" + Basic.secureInt(_ArticleID)
                        + (!Basic.isNULL(config_MembershipsTypeID) ? @" and 
                    [MembershipsType_ID]=" + Basic.secureInt(config_MembershipsTypeID) : @" and 
                    [MembershipsType_ID]=0") + @"




            DECLARE @ExpirationOnAt_From smalldatetime
            SET @ExpirationOnAt_From =  (
                        SELECT      MIN([From_OnAt]) as [From_OnAt]
                        FROM        (   
                                        SELECT  [From_OnAt]
                                        FROM    (   SELECT  [From_OnAt]
                                                            ,dbo.[f_ArticlesStructure__isShow](  [ID]
                                                                                                ,[Article_ID]
                                                                                                ,NULL
                                                                                                ,[To_OnAt]
                                                                                                ,[isActive]
                                                                                                ,1
                                                                                                ,@User_ID
                                                                                                ,@User_MembershipType_ID
                                                                                                ,@User_OnAt
                                                                                                ,1                      ) as [__isShow]
                                                        FROM    [dbo].[ArticlesStructure]
                                                        WHERE   [Article_ID]=" + Basic.secureInt(_ArticleID) + @" and 
                                                                (
                                                                    [From_OnAt] is not NULL and 
                                                                    [From_OnAt] > @User_OnAt 
                                                                )
                                                ) AS [_]
                                        WHERE   [__isShow]>=0

                                        UNION
                                        
                                        SELECT  [From_OnAt]
                                        FROM    [dbo].[ArticlesStructure_Items]
                                        WHERE   (
                                                    [From_OnAt] is not NULL and 
                                                    [From_OnAt] > @User_OnAt 
                                                ) and 
                                                dbo.[f_ArticlesStructure_ArticleID]([ArticleStructure_ID])=" + Basic.secureInt(_ArticleID) + @" and 
                                                dbo.[f_ArticlesStructureItems__isShow]( [ID]
                                                                                        ,[ArticleStructure_ID]
                                                                                        ,NULL
                                                                                        ,[To_OnAt]
                                                                                        ,[isActive]
                                                                                        ,1
                                                                                        ,@User_ID
                                                                                        ,@User_MembershipType_ID
                                                                                        ,@User_OnAt
                                                                                        ,1                      )=1

                                        UNION

                                        SELECT  [From_OnAt]
                                        FROM    (   SELECT  [From_OnAt]
                                                            ,dbo.[f_Articles__isShow](   [ID]
                                                                                        ,NULL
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
                                                                                        ,999
                                                                                        ,999
                                                                                        ,NULL
                                                                                        ,NULL                       ) as [__isShow]
                                                    FROM    [dbo].[Articles]
                                                    WHERE   (
                                                                [From_OnAt] is not NULL and 
                                                                [From_OnAt] > @User_OnAt 
                                                            ) and 
                                                            [Parent_ID]=" + Basic.secureInt(_ArticleID) + @"
                                                ) AS [_]
                                        WHERE   [__isShow]>-10
                                    ) AS [_]
                                        )




            DECLARE @ExpirationOnAt_To smalldatetime
            SET @ExpirationOnAt_To =    (
                        SELECT      MIN([To_OnAt]) as [To_OnAt]
                        FROM        (   
                                        SELECT  [To_OnAt]
                                        FROM    (   SELECT  [To_OnAt]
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
                                                        WHERE   [Article_ID]=" + Basic.secureInt(_ArticleID) + @" 
                                                ) AS [_]
                                        WHERE   [__isShow]>=0

                                        UNION
                                        
                                        SELECT  [To_OnAt]
                                        FROM    [dbo].[ArticlesStructure_Items]
                                        WHERE   dbo.[f_ArticlesStructure_ArticleID]([ArticleStructure_ID])=" + Basic.secureInt(_ArticleID) + @" and 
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

                                        UNION

                                        SELECT  [To_OnAt]
                                        FROM    (   SELECT  [To_OnAt]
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
                                                                                        ,999
                                                                                        ,999
                                                                                        ,NULL
                                                                                        ,NULL                       ) as [__isShow]
                                                    FROM    [dbo].[Articles]
                                                    WHERE   [Parent_ID]=" + Basic.secureInt(_ArticleID) + @"
                                                ) AS [_]
                                        WHERE   [__isShow]>-10
                                    ) AS [_]
                                        )






            DECLARE @ExpirationOnAt smalldatetime
            SET @ExpirationOnAt =  dbo.[DateTime__selectEarlier](   @ExpirationOnAt_From,
                                                                    @ExpirationOnAt_To          )





            INSERT INTO [dbo].[Published_HTML]
                ([rel_Type]
                ,[rel_ID]
                ,[Lang_ID]
                ,[MembershipsType_ID]
                ,[ExpirationOnAt]
                ,[HTML])
            VALUES
                (33
                ," + Basic.secureInt(_ArticleID) + @"
                ," + Basic.secureInt(config_LangID) + @"
                ," + (!Basic.isNULL(config_MembershipsTypeID) ? Basic.secureInt(config_MembershipsTypeID) : "0") + @"
                ,dbo.[DateTime_NtoMax](@ExpirationOnAt)
                ,N'" + Basic.secureStr(var_RET) + @"')

                                    ");


        return var_RET;
    }
    public string ArticleStructure_HTML(object _ArticleID)
    {
        string str_retVal = "";
        string str_SQL =
            Basic_SQL()
            + @"

                DECLARE @MembershipType_ID bigint
                SET @MembershipType_ID=@User_MembershipType_ID

                DECLARE @Article_ID bigint
                SET @Article_ID=" + Basic.secureInt(_ArticleID) + @"



            "
            + ArticleStructure_SQL(_ArticleID, null, null)
            + @"


               


                DECLARE @Category_ID bigint

                IF (    @Category_ID is NULL and 
                        @Article_ID is not NULL     )
                BEGIN

                    SET @Category_ID=dbo.[f_Articles__CategoryID](  @Article_ID
                                                                    ,NULL
                                                                    ,NULL
                                                                    ,0
                                                                    ,999        )
                END




                SELECT  [ID]
                        ,[Name*]
                        ,[isDirectItems]
                        ,[ListIcon_SVG]
                        ,[ArticlesStructureItem_LinkType]
                FROM    [dbo].[Categories_Types]
                WHERE   [ID]=dbo.[f_Categories_ListStructureTypeID](@Category_ID)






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
                ORDER BY    [preOrder] desc,
                            (([Shows]*1000)/dbo.[int_Nto1]([Weight])) * [preOrder] asc,
                            (([Clicks]*1000)/dbo.[int_Nto1]([Weight])) * [preOrder] asc,
                            [Order] asc


                                                ";
        

        DataSet DS = ref_Basic.DBAcc.DataSetSel(str_SQL);

        //xxxxxxxxx
        if(Basic.f_DS_isEmpty(DS))
            return str_retVal;
        //xxxxxxxxx

        foreach (DataRow DR in DS.Tables[0].Rows)
        {

            if (!string.IsNullOrEmpty(str_retVal))
            {
                str_retVal += " <div class='clear'></div>   ";
            }

            //-----------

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
                str_Style += "background: url(\"/Photos/Articles/" + _ArticleID.ToString() + "/Structure/" + DR["ID"].ToString() + "/image/L.png\") no-repeat; background-size: cover; background-clip: border-box; background-position: center;";
            }
            #endregion

            //-----------

            str_retVal += Structure_outerHTML(DR["Type_ID"], DR);

            string arr_ItemHTML="";
            switch (Convert.ToInt32(DR["Type_ID"]))
            {
                case 254:
                case 255:
                    break;
                default:
                    arr_ItemHTML = ArticleStructureItems_HTML(_ArticleID, DR["ID"].ToString(), DR["Type_ID"].ToString(), !Basic.f_DS_isEmpty(DS, 1) ? DS.Tables[1] : null);
                    break;
            }
            str_retVal = str_retVal.Replace("[!--Style--]", str_Style)
                .Replace("[--Title--]",!Basic.isNULL(DR["Title"])?"<h2 class='-Structure-Title'>"+DR["Title"].ToString()+"</h2>":"")
                .Replace("[--Description--]", !Basic.isNULL(DR["Description"]) ? "<h6 class='-Structure-Description'>" + DR["Description"].ToString() + "</h6>" : "")
                .Replace("<!--+Items-->", arr_ItemHTML);

        }

        if (!Basic.f_DS_isEmpty(DS, 2))
            DR_Article = DS.Tables[2].Rows[0];

        return str_retVal;
    }
    public string Structure_outerHTML(object _StructureType, DataRow _ArticleStructure_DR)
    {
        string str_retVal = "";

        #region Add Section title
        switch (Convert.ToInt32(_StructureType))
        {
            case -999:    //Quiz
                #region xxxxx
                str_retVal += @"
                                ";
                #endregion
                break;
            default:
                #region xxxxx
                str_retVal += @"
                    
                                <!--SectionHeader*
                            <div class='container -Title'>
                            <div class='section-title'>
                            <h3>[--Title--]</h3>
                            <p>[--Description--]</p>
                            </div>
                            </div>
                                *SectionHeader-->

                            ";
                #endregion
                break;
        }
        #endregion

        #region Form Outer
        switch (Convert.ToInt32(_StructureType))
        {
            case 1:    //Free area
                #region xxxxx
                str_retVal += @"

                    <div class='container'>
                    <div class='row'>
                    <div class='wpb_column vc_column_container vc_col-sm-12'>
                    <div class='vc_column-inner'>
                    <div class='wpb_wrapper'>
                    <div class='clearfix'></div>
	                <div class='wpb_text_column wpb_content_element ' >
		            <div class='wpb_wrapper'>
			                    
                        <!--+Items-->

		            </div>
	                </div>
                    </div>
                    </div>
                    </div>
                    </div>
                    </div>

                                ";
                #endregion
                break;
            case 2:    //Photo
            case 3:    //Video
                #region xxxxx
                str_retVal += @"

                    <div class='container'>
                    <div class='row'>
                    <div class='wpb_column vc_column_container vc_col-sm-12'>
                    <div class='vc_column-inner'>
                    <div class='wpb_wrapper'>
                    <div class='gallery-items  min-pad lightgallery   fl-wrap '>

                        <!--+Items-->

                    </div>
                    </div>
                    </div>
                    </div>
                    </div>
                    </div>

                            ";
                #endregion
                break;
            case 11:    //Multi-carousel
                #region xxxxx
                str_retVal += @"

                    <div class='container'>
                    <div class='blog-media fl-wrap fl-wrap with-images images'>
                    <div class='single-slider-wrap'>
                    <div class='single-slider fl-wrap'>
                    <div class='swiper-container'>
                    <div class='swiper-wrapper lightgallery'>

                        <!--+Items-->

                    </div>
                    <div class='ss-slider-pagination_wrap'>
                        <div class='ss-slider-pagination'></div>
                    </div>
                    <div class='ss-slider-cont ss-slider-cont-prev'><i class='fal fa-angle-left'></i></div>
                    <div class='ss-slider-cont ss-slider-cont-next'><i class='fal fa-angle-right'></i></div>
                    </div>
                    </div>
                    </div>
                    </div>   
                    </div>

                            ";
                #endregion
                break;
            case 21:    //Multi-list-Photos
                #region xxxxx
                str_retVal += @"

                    <div class='container'>
                    <div class='row'>
                    <div class='wpb_column vc_column_container vc_col-sm-12'>
                    <div class='vc_column-inner'>
                    <div class='wpb_wrapper'>
                    <div class='gallery-items big-pad  two-column white-anim fl-wrap'>
								
                        <!--+Items-->									
                                      									                                 
                    </div>
                    </div>
                    </div>
                    </div>
                    </div>
                    </div>

                            ";
                #endregion
                break;
            case 31:    //Multi-list-Details
                #region xxxxx
                str_retVal += @"

                    <div class='container'>
					<div class='gallery-items big-pad fl-wrap products columns-2'>
                                
                        <!--+Items-->
                                
                    </div>	                                                                                                 
                    </div>

                            ";
                #endregion
                break;
            case 255:   //Quiz
                #region xxxxx
                str_retVal += @"
                                    <!--QuizStructureID-" + _ArticleStructure_DR["ArticleStructure_ID"] .ToString()+ @"-->
                              ";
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
                                        config_LangSymb,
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

        str_retVal = str_retVal.Replace("[--needPermission-requestLink--]", "../../Control/Article-Permission/?1=1&retURL=" + HttpContext.Current.Server.UrlEncode(HttpContext.Current.Request.RawUrl) + "&ArticleID=[--ArticleID--]")
                                .Replace("[--needPermission-hasCurrentLink--]", "../User-Content Permissions/");
            
        return str_retVal;
    }
}

