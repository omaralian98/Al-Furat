import { Component, OnInit } from '@angular/core';
import { GalleryItem } from '../../models/GalleryItem';

@Component({
  selector: 'app-gallery',
  standalone: false,
  templateUrl: './gallery.component.html',
  styleUrl: './gallery.component.css'
})
export class GalleryComponent implements OnInit {
  items: GalleryItem[] = [];

  ngOnInit(): void {
    this.items.push({
      order: 4,
      src: "../../../assets/images/gallery/2.jpg",
      text: "Nulla vel sodales tellus, quis condimentum enim. Nunc porttitor venenatis feugiat. Etiam quis faucibus erat, non accumsan leo. Aliquam erat volutpat. Vestibulum ac faucibus eros. Cras ullamcorper gravida tellus ut consequat. Nulla vel sodales tellus, quis condimentum enim. Nunc porttitor venenatis feugiat. Etiam quis faucibus erat, non accumsan leo. Aliquam erat volutpat. Vestibulum ac faucibus eros. Cras ullamcorper gravida tellus ut consequat. Nulla vel sodales tellus, quis condimentum enim. Nunc porttitor venenatis feugiat. Etiam quis faucibus erat, non accumsan leo. Aliquam erat volutpat. Vestibulum ac faucibus eros. Cras ullamcorper gravida tellus ut consequat. Nulla vel sodales tellus, quis condimentum enim. Nunc porttitor venenatis feugiat. Etiam quis faucibus erat, non accumsan leo. Aliquam erat volutpat. Vestibulum ac faucibus eros. Cras ullamcorper gravida tellus ut consequat. Nulla vel sodales tellus, quis condimentum enim. Nunc porttitor venenatis feugiat. Etiam quis faucibus erat, non accumsan leo. Aliquam erat volutpat. Vestibulum ac faucibus eros. Cras ullamcorper gravida tellus ut consequat. Nulla vel sodales tellus, quis condimentum enim. Nunc porttitor venenatis feugiat. Etiam quis faucibus erat, non accumsan leo. Aliquam erat volutpat. Vestibulum ac faucibus eros. Cras ullamcorper gravida tellus ut consequat. Nulla vel sodales tellus, quis condimentum enim. Nunc porttitor venenatis feugiat. Etiam quis faucibus erat, non accumsan leo. Aliquam erat volutpat. Vestibulum ac faucibus eros. Cras ullamcorper gravida tellus ut consequat. Nulla vel sodales tellus, quis condimentum enim. Nunc porttitor venenatis feugiat. Etiam quis faucibus erat, non accumsan leo. Aliquam erat volutpat. Vestibulum ac faucibus eros. Cras ullamcorper gravida tellus ut consequat.",
      columnsCount: 3,
      rowsCount: 2,
      subItems: [
        {
          src: "../../../assets/images/gallery/3.jpg",
          text: "The second best"
        },
        {
          src: "../../../assets/images/gallery/4.jpg",
          text: "The second best"
        },
        {
          src: "../../../assets/images/gallery/5.jpg",
          text: "The second best"
        }
      ]
    });
    this.items.push({
      order: 1,
      src: "../../../assets/images/gallery/3.jpg",
      columnsCount: 3
    });
    this.items.push({
      order: 2,
      src: "../../../assets/images/gallery/4.jpg",
    });
    this.items.push({
      order: 3,
      src: "../../../assets/images/gallery/5.jpg",
    });
    this.items.push({
      src: "../../../assets/images/gallery/6.jpg",
    });
    this.items.push({
      src: "../../../assets/images/gallery/7.jpg",
    });
    this.items.push({
      src: "../../../assets/images/gallery/8.jpg",
    });
    this.items.push({
      src: "../../../assets/images/gallery/9.jpg",
    });
    this.items.push({
      src: "../../../assets/images/gallery/10.jpg",
    });
    this.items.push({
      src: "../../../assets/images/gallery/11.jpg",
    });
    this.items.push({
      src: "../../../assets/images/gallery/12.jpg",
    });
    this.items.push({
      src: "../../../assets/images/gallery/13.jpg",
    });
    this.items.push({
      src: "../../../assets/images/gallery/14.jpg",
    });
    this.items.push({
      src: "../../../assets/images/gallery/15.jpg",
    });

    this.items.sort(this.compare);
  }

  compare(a: GalleryItem, b: GalleryItem): number {
    const orderA = a.order ?? Infinity; 
    const orderB = b.order ?? Infinity;
    return orderA - orderB;
  }
}
