from PIL import Image
import os

files = ['f1.png', 'f2.png', 'f3.png', 'f4.png']
base_path = r'C:\Du_An_Nho\NRO_CNN\Assets\Sprites\Player\Nam'

for f in files:
    img_path = os.path.join(base_path, f)
    if os.path.exists(img_path):
        with Image.open(img_path) as img:
            print(f"{f}: {img.size}")
    else:
        print(f"{f} not found")
