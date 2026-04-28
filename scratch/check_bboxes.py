from PIL import Image
import os

files = ['f1.png', 'f2.png', 'f3.png', 'f4.png']
base_path = r'C:\Du_An_Nho\NRO_CNN\Assets\Sprites\Player\Nam'

for f in files:
    img_path = os.path.join(base_path, f)
    if os.path.exists(img_path):
        with Image.open(img_path).convert("RGBA") as img:
            bbox = img.getbbox()
            if bbox:
                width = bbox[2] - bbox[0]
                height = bbox[3] - bbox[1]
                print(f"{f}: bbox={bbox}, size={width}x{height}")
            else:
                print(f"{f}: empty")
    else:
        print(f"{f} not found")
