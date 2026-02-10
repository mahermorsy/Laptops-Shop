var AjaxGetSettings = {
    GetAll: function () {
        Helper.AjaxCallGet("https://localhost:7010/api/Settings", {}, "json",
            function (response) {
                var settings = response.data || response;  // أمان أكتر

                // استخدم الأسماء الحقيقية اللي ظهرت في الـ console
                $("#FaceBookLink").attr("href", settings.faceBooknumber || "#");
                $("#whatsappLink").attr("href", settings.whatsApp || settings.whatsapp || "#");
                $("#youtubeink").attr("href", settings.youtubeLink || settings.youtubelink || "#"); // لو موجود
                $("#instagramLink").attr("href", settings.instigramlink || "#");
                $("#AddressLink").attr("href", settings.address || "#");

                // اختياري: لو الرابط مش موجود أو فاضي → حط # عشان ما يعملش reload
                $('a[href="undefined"], a[href=""], a[href="#"]').each(function () {
                    $(this).attr("href", "#");
                });
            },
            function (err) {
                console.error("Error loading settings", err);
            }
        );
    }
};