// import { Component } from '@angular/core';

// @Component({
//   selector: 'app-todo',
//   templateUrl: './todo.component.html',
// })
// export class TodoComponent {
// }


import { Component, OnInit } from '@angular/core';
import { Todo } from '../models/todo.model';
import { TodoService } from '../services/todo.service';

@Component({
  selector: 'app-todo',
  templateUrl: './todo.component.html',
  styleUrls: ['./todo.component.css']
})
export class TodoComponent implements OnInit {
  todos: Todo[] = [];
  newTitle = '';

  constructor(private todoService: TodoService) {}

  ngOnInit(): void {
    console.log('component loading...')
    this.load();
  }

  load(): void {
    this.todoService.getTodos().subscribe({
      next: res => this.todos = res,
      error: err => console.error('Failed to load todos', err)
    });
  }

  add(): void {
    const title = this.newTitle?.trim();
    if (!title) return;
    this.todoService.addTodo({ title, isDone: false })
      .subscribe({
        next: todo => {
          this.todos.unshift(todo);
          this.newTitle = '';
        },
        error: err => console.error('Add failed', err)
      });
  }

  toggle(todo: Todo): void {
    this.todoService.updateTodo(todo.id!, { isDone: !todo.isDone, title: todo.title })
      .subscribe({
        next: updated => {
          todo.isDone = updated.isDone;
        },
        error: err => console.error('Toggle failed', err)
      });
  }

  remove(id?: number): void {
    if (id == null) return;
    this.todoService.deleteTodo(id)
      .subscribe({
        next: () => this.todos = this.todos.filter(t => t.id !== id),
        error: err => console.error('Delete failed', err)
      });
  }
}
