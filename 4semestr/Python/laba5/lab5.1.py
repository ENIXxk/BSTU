import tkinter as tk
from tkinter import filedialog, messagebox
from PIL import Image, ImageTk, ImageEnhance, ImageFilter


class ImageEditor(tk.Tk):
    def __init__(self):
        super().__init__()

        self.title("Image Editor")
        self.geometry("750x500")
        self.image = None
        self.image_copy = None
        self.tk_image = None

        self.canvas = tk.Canvas(self, bg="gray", width=500, height=300)
        self.canvas.grid(row=0, column=0, padx=10, pady=10, rowspan=2)

        right_buttons_frame = tk.Frame(self)
        right_buttons_frame.grid(row=0, column=1, sticky="n", padx=5, pady=10)

        tk.Button(right_buttons_frame, text="Open", command=self.open_image, width=10).pack(pady=5)
        tk.Button(right_buttons_frame, text="Save", command=self.save_image, width=10).pack(pady=5)
        tk.Button(right_buttons_frame, text="Reset", command=self.reset_image, width=10).pack(pady=5)

        bottom_frame = tk.Frame(self)
        bottom_frame.grid(row=3, column=0, padx=10, pady=10)

        tk.Button(bottom_frame, text="Rotate", command=self.rotate_image).grid(row=0, column=0, padx=5)
        tk.Button(bottom_frame, text="Grayscale", command=self.to_grayscale).grid(row=0, column=1, padx=5)

        tk.Button(bottom_frame, text="Blur", command=self.apply_blur).grid(row=0, column=2, padx=5)
        tk.Button(bottom_frame, text="Sharpen", command=self.apply_sharpen).grid(row=0, column=3, padx=5)

        self.contrast_slider = tk.Scale(
            bottom_frame,
            from_=0.5,
            to=2.0,
            resolution=0.1,
            orient="horizontal",
            label="Contrast"
        )
        self.contrast_slider.set(1.0)
        self.contrast_slider.grid(row=1, column=0, columnspan=4, pady=5, sticky="ew")

        tk.Button(bottom_frame, text="Contrast", command=self.change_contrast).grid(row=2, column=0, columnspan=4, pady=5)

    def open_image(self):
        file_path = filedialog.askopenfilename(filetypes=[("Image files", "*.jpg;*.jpeg;*.png;")])
        if file_path:
            self.image = Image.open(file_path)
            self.show_image()
            self.image_copy = self.image

    def reset_image(self):
            self.image = self.image_copy
            self.show_image()

    def save_image(self):
        if self.image:
            file_path = filedialog.asksaveasfilename(
                defaultextension=".png",
                filetypes=[("PNG files", "*.png"), ("JPEG files", "*.jpg")]
            )
            if file_path:
                self.image.save(file_path)
                messagebox.showinfo("Success", "Image saved!")

    def rotate_image(self):
        if self.image:
            self.image = self.image.rotate(90, expand=True)
            self.show_image()

    def to_grayscale(self):
        if self.image:
            self.image = self.image.convert("L")
            self.show_image()

    def change_contrast(self):
        if self.image:
            factor = self.contrast_slider.get()
            enhancer = ImageEnhance.Contrast(self.image)
            self.image = enhancer.enhance(factor)
            self.show_image()

    def apply_blur(self):
        if self.image:
            self.image = self.image.filter(ImageFilter.BLUR)
            self.show_image()

    def apply_sharpen(self):
        if self.image:
            self.image = self.image.filter(ImageFilter.SHARPEN)
            self.show_image()

    def show_image(self):
        if self.image:
            img = self.image.resize((500, 300))
            self.tk_image = ImageTk.PhotoImage(img)
            self.canvas.create_image(250, 150, image=self.tk_image, anchor="center")


if __name__ == "__main__":
    app = ImageEditor()
    app.mainloop()