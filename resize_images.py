from PIL import Image
import os

def get_content_bbox(img):
    img = img.convert("RGBA")
    data = img.getdata()
    left, top, right, bottom = img.width, img.height, 0, 0
    found = False
    for y in range(img.height):
        for x in range(img.width):
            pixel = data[y * img.width + x]
            # Detect non-background pixels (ignoring white/transparent)
            if pixel[3] > 0 and (pixel[0] < 250 or pixel[1] < 250 or pixel[2] < 250):
                left = min(left, x)
                top = min(top, y)
                right = max(right, x)
                bottom = max(bottom, y)
                found = True
    if found:
        return (left, top, right + 1, bottom + 1)
    return None

def process_frames(file_paths, output_dir, target_frame_size=(256, 256)):
    if not os.path.exists(output_dir):
        os.makedirs(output_dir)

    frames_content = []
    max_height = 0

    # Step 1: Extract content and find max height
    for path in file_paths:
        with Image.open(path) as img:
            bbox = get_content_bbox(img)
            if bbox:
                content = img.crop(bbox)
                frames_content.append(content)
                max_height = max(max_height, content.height)
            else:
                frames_content.append(None)

    print(f"Target max height: {max_height}")

    # Step 2: Scale and center frames
    processed_images = []
    for i, content in enumerate(frames_content):
        if content is None:
            processed_images.append(Image.new("RGBA", target_frame_size, (0, 0, 0, 0)))
            continue

        # Scale ALL frames to match max_height
        scale_factor = max_height / content.height
        new_width = int(content.width * scale_factor)
        new_height = int(content.height * scale_factor)
        
        scaled_content = content.resize((new_width, new_height), Image.Resampling.LANCZOS)
        
        # Create new canvas with transparency
        new_frame = Image.new("RGBA", target_frame_size, (0, 0, 0, 0))
        
        # Center horizontally, align bottom with 20px padding
        paste_x = (target_frame_size[0] - new_width) // 2
        paste_y = target_frame_size[1] - new_height - 20 
        
        new_frame.paste(scaled_content, (paste_x, paste_y), scaled_content)
        
        output_path = os.path.join(output_dir, os.path.basename(file_paths[i]))
        new_frame.save(output_path)
        processed_images.append(new_frame)
        print(f"Processed {file_paths[i]} -> {output_path} (Scaled to: {new_width}x{new_height})")

    # Step 3: Create a combined strip for preview
    strip_w = target_frame_size[0] * len(processed_images)
    strip_h = target_frame_size[1]
    strip = Image.new("RGBA", (strip_w, strip_h), (255, 255, 255, 255)) # White bg for visibility
    for i, img in enumerate(processed_images):
        strip.paste(img, (i * target_frame_size[0], 0), img)
    
    strip_path = os.path.join(output_dir, "combined_strip.png")
    strip.save(strip_path)
    print(f"Preview strip saved to: {strip_path}")

if __name__ == "__main__":
    base_dir = r'C:\Du_An_Nho\NRO_CNN\Assets\Sprites\Player\Nam'
    files = [
        os.path.join(base_dir, 'f1.png'),
        os.path.join(base_dir, 'f2.png'),
        os.path.join(base_dir, 'f3.png'),
        os.path.join(base_dir, 'f4.png')
    ]
    process_frames(files, base_dir)
