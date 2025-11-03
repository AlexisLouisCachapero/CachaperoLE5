import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Post } from '../../models/post.model';

@Component({
  selector: 'app-list-posts',
  standalone: true,
  imports: [],
  templateUrl: './list-posts.html',
  styleUrls: ['./list-posts.css']
})
export class ListPostsComponent implements OnInit {
  posts?: Post[] = [];

  constructor(private http: HttpClient) { }

  ngOnInit(): void {
    this.initData();
  }

  initData(): void {
    this.http.get<Post[]>('https://localhost:53868/api/post')
      .subscribe({
        next: (data) => {
          this.posts = data;
          console.log(this.posts);
        },
        error: (err) => {
          console.error('Error fetching posts:', err);
        }
      });
  }
}
