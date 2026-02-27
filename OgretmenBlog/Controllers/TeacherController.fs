namespace OgretmenBlog.Controllers

open Microsoft.AspNetCore.Mvc

type TeacherController() =
    inherit Controller()

    member this.Index() =
        this.View()