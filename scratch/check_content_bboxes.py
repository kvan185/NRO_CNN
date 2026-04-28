from PIL import Image
import os

files = ['f1.png', 'f2.png', 'f3.png', 'f4.png']
base_path = r'C:\Du_An_Nho\NRO_CNN\Assets\Sprites\Player\Nam'

def get_content_bbox(img):
    # Convert to RGBA
    img = img.convert("RGBA")
    data = img.getdata()
    
    # Assume background is the color at (0,0) or white
    bg_color = data[0]
    
    left, top, right, bottom = img.width, img.height, 0, 0
    found = False
    
    for y in range(img.height):
        for x in range(img.width):
            pixel = data[y * img.width + x]
            # Check if pixel is different from bg_color (with some tolerance)
            # Or if it's not white (255, 255, 255)
            if pixel[3] > 0 and (pixel[0] < 250 or pixel[1] < 250 or pixel[2] < 250):
                left = min(left, x)
                top = min(top, y)
                right = max(right, x)
                bottom = max(bottom, y)
                found = True
    
    if found:
        return (left, top, right + 1, bottom + 1)
    return None

for f in files:
    img_path = os.path.join(base_path, f)
    if os.path.exists(img_path):
        with Image.open(img_path) as img:
            bbox = get_content_bbox(img)
            if bbox:
                width = bbox[2] - bbox[0]
                height = bbox[3] - bbox[1]
                print(f"{f}: content_bbox={bbox}, size={width}x{height}")
            else:
                print(f"{f}: no content found")
    else:
        print(f"{f} not found")
