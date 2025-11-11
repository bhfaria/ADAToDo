using ADAToDo.Model;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ADAToDo.Controllers
{
    public class TodoController : ControllerBase
    {
        List<TodoModel> listaTodos;
        
        int nextId = 1;
        
        private void AddTodoToList(string description, bool isCompleted)
        {
            var todo = new TodoModel(nextId, description, isCompleted);
            listaTodos.Add(todo);
            nextId++;
        }
        
        public TodoController()
        {
            this.listaTodos = new List<TodoModel>();
            AddTodoToList("Concluir o Módulo 2", false);
            AddTodoToList("Revisar o conteúdo do Módulo 1", true);
            AddTodoToList("Participar do fórum de discussões", false);
            AddTodoToList("Realizar o quiz do Módulo 2", false);
        }


        [HttpGet("api/todo")]
        public IActionResult GetTodos()
        {
            return Ok(listaTodos);
        }


        [HttpGet("api/todo/{id}")]
        public IActionResult GetTodoById(int id)
        {
            var todo = listaTodos.Find(t => t.Id == id);
            if (todo == null)
            {
                return NotFound();
            }
            return Ok(todo);
        }
    }
}
