using GerenciadorDeNoticias.Application.Interfaces.IServices;
using GerenciadorDeNoticias.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDeNoticias.Controllers
{

    public class TagController(ITagServices tagServices) : Controller
    {

        public async Task<IActionResult> Index()
        {
            var tags = await tagServices.GetAllAsync();
            return View(tags);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id = 0)
        {
            if (id == 0) return RedirectToAction(nameof(Index));

            var tag = await tagServices.GetTagByIdAsync(id);
            if (tag.Id == 0) return RedirectToAction(nameof(Index));

            return View(tag);

        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id = 0)
        {
            if (id == 0) return RedirectToAction(nameof(Index));

            var tag = await tagServices.GetTagByIdAsync(id);
            if (tag.Id == 0) return RedirectToAction(nameof(Index));

            return View(tag);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TagViewModel tagViewModel)
        {
            if (ModelState.IsValid)
            {

                if (await tagServices.TagExistsAsync(tagViewModel.Descricao!))
                {
                    ModelState.AddModelError("Descricao", "Já existe uma tag com esta descrição.");
                    return View(tagViewModel);

                }

                bool _success = await tagServices.CreateAsync(tagViewModel);

                if (!_success)
                {
                    ModelState.AddModelError("Descricao", "Falha a cadastar a Tag.");
                    return View(tagViewModel);
                }

                return RedirectToAction(nameof(Index));

            }

            return View(tagViewModel);
        }
                
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Descricao")] TagViewModel tagViewModel)
        {
            if (id != tagViewModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    bool _success = await tagServices.UpdateAsync(tagViewModel);

                    if (!_success)
                    {
                        ModelState.AddModelError("Descricao", "Já existe uma tag com esta descrição.");
                        return View(tagViewModel);

                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await tagServices.TagExistsAsync(tagViewModel.Id))
                        return RedirectToAction(nameof(Index));
                    else
                    {
                        ModelState.AddModelError("Descricao", "O registro foi modificado por outro usuário. Por favor, recarregue a página e tente novamente.");
                        return View(tagViewModel);
                    }
                        
                }

                return RedirectToAction(nameof(Index));

            }
            return View(tagViewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tagViewModel = await tagServices.GetTagByIdAsync(id);

            bool _success = false;
            if (tagViewModel != null)
                _success = await tagServices.RemoveAsync(tagViewModel);

            if (!_success)
            {
                ModelState.AddModelError("Descricao", "Falha a remover a Tag.");
                return View(tagViewModel);
            }

            return RedirectToAction(nameof(Index));

        }

    }

}
