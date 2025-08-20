using GerenciadorDeNoticias.Application.Interfaces.IServices;
using GerenciadorDeNoticias.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDeNoticias.Controllers
{
    public class NoticiaController(INoticiasServices noticiasServices, ITagServices tagServices) : Controller
    {

        public async Task<IActionResult> Index()
        {
            return View(await noticiasServices.GetAllAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var viewModel = new NoticiaViewModel
            {
                AvailableTags = await tagServices.GetAllAsync()
            };
            return PartialView("_NoticiaForm", viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var noticiaViewModel = await noticiasServices.GetNoticiaByIdAsync(id);

            if (noticiaViewModel == null) return NotFound();

            noticiaViewModel.AvailableTags = await tagServices.GetAllAsync();

            return PartialView("_NoticiaForm", noticiaViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id = 0)
        {
            if (id == 0) return RedirectToAction(nameof(Index));

            var noticiaViewModel = await noticiasServices.GetNoticiaByIdAsync(id);

            if (noticiaViewModel.Id == 0) return RedirectToAction(nameof(Index));

            return View(noticiaViewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NoticiaViewModel viewModel)
        {

            if (!ModelState.IsValid)
            {
                var errorMessages = ModelState.Values
                                            .SelectMany(v => v.Errors)
                                            .Select(e => e.ErrorMessage)
                                            .ToList();

                return Json(new { success = false, msg = string.Join("<br>", errorMessages) });
            }

            bool _success = await noticiasServices.CreateAsync(viewModel, 1);// Mock - em um usuário do sistema real, pegaria do usuário logado
            var _msg = !_success ? "Titulo da notícia já cadastrado." : "";

            return Json(new { success = _success, msg = _msg });

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NoticiaViewModel noticiaViewModel)
        {

            if (id != noticiaViewModel.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                var errorMessages = ModelState.Values
                                            .SelectMany(v => v.Errors)
                                            .Select(e => e.ErrorMessage)
                                            .ToList();

                return Json(new { success = false, msg = string.Join("<br>", errorMessages) });
            }

            try
            {
                bool _success = await noticiasServices.UpdateAsync(noticiaViewModel);
                if (!_success)
                    return Json(new { success = false, msg = "O Título da noticia já encontra-se cadastrado." });
            }
            catch (DbUpdateConcurrencyException)
            {
                var noticiaModel = await noticiasServices.GetNoticiaByIdAsync(noticiaViewModel.Id);

                if (noticiaModel == null)
                    return NotFound();
                else
                    return Json(new { success = false, msg = "O registro foi modificado por outro usuário. Por favor, recarregue a página e tente novamente." });

            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            return Json(new { success = true, msg = "" });

        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {

            var noticiaViewModel = await noticiasServices.GetNoticiaByIdAsync(id);

            bool _success = false;
            if (noticiaViewModel != null)
                _success = await noticiasServices.RemoveAsync(noticiaViewModel.Id);

            if (!_success)
            {
                ModelState.AddModelError("Descricao", "Falha a excluir a notícia.");
                return View(noticiaViewModel);
            }

            return RedirectToAction(nameof(Index));

        }

    }
}
