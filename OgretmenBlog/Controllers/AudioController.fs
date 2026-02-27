namespace OgretmenBlog.Controllers

open System
open System.IO
open Microsoft.AspNetCore.Mvc
open Microsoft.AspNetCore.Http
open Microsoft.AspNetCore.Hosting

type AudioController(env: IWebHostEnvironment) =
    inherit Controller()

    let uploadRoot = Path.Combine(env.WebRootPath, "uploads", "audio")

    member private this.EnsureUploadDir() =
        if not (Directory.Exists(uploadRoot)) then
            Directory.CreateDirectory(uploadRoot) |> ignore

    member private this.GetAudioFiles() =
        this.EnsureUploadDir()

        Directory.EnumerateFiles(uploadRoot)
        |> Seq.map Path.GetFileName
        |> Seq.sortDescending
        |> Seq.toList

    member this.Index() =
        let files = this.GetAudioFiles()
        this.View(files)

    [<HttpPost>]
    member this.Upload(file: IFormFile) =
        this.EnsureUploadDir()

        if isNull file || file.Length = 0L then
            this.TempData["Msg"] <- "Lütfen bir ses dosyası seç."
            this.RedirectToAction("Index") :> IActionResult
        else
            let ext = (Path.GetExtension(file.FileName)).ToLowerInvariant()
            let allowed = set [ ".mp3"; ".wav"; ".ogg"; ".m4a" ]

            if not (allowed.Contains ext) then
                this.TempData["Msg"] <- "Sadece mp3, wav, ogg, m4a yükleyebilirsin."
                this.RedirectToAction("Index") :> IActionResult
            else
                // Güvenli dosya adı: GUID + uzantı
                let guidN = Guid.NewGuid().ToString("N")
                let safeName = guidN + ext

                let savePath = Path.Combine(uploadRoot, safeName)

                use stream = new FileStream(savePath, FileMode.Create)
                file.CopyTo(stream)

                this.TempData["Msg"] <- "Yüklendi ✅"
                this.RedirectToAction("Index") :> IActionResult