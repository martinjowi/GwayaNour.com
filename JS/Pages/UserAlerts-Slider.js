
function UserAlertsSlider_1_onclick() {
    //Memberships
    document.location = "../User-Account/?section=memberships";
}

function UserAlertsSlider_2_onclick() {
    //Content permissions
    document.location = "../User-Content Permissions/";
}

function UserAlertsSlider_3_onclick() {
    //Certificates
    document.location = "../User-Certificates/";
}

function UserAlertsSlider_4_onclick() {
    //Enquiries result
    document.location = "../User-Enquiries/";
}

function UserAlertsSlider_5_onclick() {
    //Quiz result
    document.location = "../User-Quizzes/";
}

function UserAlertsSlider_6_onclick(_ID) {
    //Current quiz
    document.location = "../Page/?QuizID=" + _ID + "&#QuizSection_" + _ID;
}

function UserAlertsSlider_7_onclick(_ID) {
    //Current article
    document.location = "../Page/?ArticleID="+_ID;
}

function UserAlertsSlider_8_onclick() {
    //Permission deadline
    document.location = "../User-Content Permissions/";
}

function UserAlertsSlider_9_onclick() {
    //Quiz redo requests
    document.location = "../User-Quizzes Redo/";
}