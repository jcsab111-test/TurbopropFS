import shutil
from pathlib import Path


def move_folders_from_list(list_file_name, destination_folder_name):
    list_file = Path(list_file_name)
    dest_dir = Path(destination_folder_name)

    # 1. Check if the text file actually exists
    if not list_file.exists():
        print(f"Skipping: '{list_file_name}' not found.")
        return

    # 2. Create the destination folder (Assets or Scripts) if it doesn't exist
    dest_dir.mkdir(exist_ok=True)

    # 3. Read the file and move the folders
    with open(list_file, "r", encoding="utf-8") as f:
        for line in f:
            # Clean up whitespace and remove trailing slashes like "folder/"
            folder_name = line.strip().rstrip("/")

            if not folder_name:
                continue  # Skip empty lines

            source_dir = Path(folder_name)

            # Check if the folder to move actually exists in the current directory
            if source_dir.is_dir():
                try:
                    # shutil.move handles the moving of directories seamlessly
                    shutil.move(str(source_dir), str(dest_dir / source_dir.name))
                    print(f"Moved: {folder_name}/ -> {destination_folder_name}/")
                except Exception as e:
                    print(f"Error moving {folder_name}: {e}")
            else:
                print(
                    f"Notice: Folder '{folder_name}' listed in {list_file_name} does not exist."
                )


# Run the function for both files
print("--- Processing files.txt ---")
move_folders_from_list("files.txt", "Assets")

print("\n--- Processing files1.txt ---")
move_folders_from_list("files1.txt", "Scripts")