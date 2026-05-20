using Academico.Models;
using Microsoft.AspNetCore.Mvc;

namespace Academico.Controllers
{
    public class AcademicoController : Controller

    {
        private static List<Aluno> alunos = new List<Aluno>()
        {
            new Aluno { Id = 1, Nome = "UgoLamana", Email = "Coelhou@gmail.com", DataNascimento = new DateTime(2004,07,13)}
        };
        public IActionResult Index()
        {
            return View(alunos);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Aluno aluno)
        {
            aluno.Id = alunos.Count + 1;
            alunos.Add(aluno);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int? id) 
        {
            if(id == null)
            {
                return NotFound();
            }

            var aluno = alunos.Where(a => a.Id == id).FirstOrDefault();
            if (aluno == null)
            {
                return NotFound();
            }

            return View(aluno);       
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Aluno aluno)
        {
            var existente = alunos.Where(a => a.Id == aluno.Id).FirstOrDefault();
            if (existente != null)
            {
                alunos.Remove(existente);
            }
            alunos.Add(aluno);
            return RedirectToAction("Index");  
        }

        // GET: Academico/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aluno = alunos.Where(a => a.Id == id).FirstOrDefault();
            if (aluno == null)
            {
                return NotFound();
            }

            return View(aluno);
        }

        // POST: Academico/Delete/5
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var aluno = alunos.Where(a => a.Id == id).FirstOrDefault();
            if (aluno != null)
            {
                alunos.Remove(aluno);
            }
            return RedirectToAction("Index");
        }
    }
}
