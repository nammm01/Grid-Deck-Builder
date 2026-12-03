# Bleak Board

## Game Overview
Bleak board adalah game 2D isometric turn based tactical deckbuilder yang terinspirasi dari game SpongeBob squarepants atlantis squareoff dan Slay the spire. setiap pertarungan berlangsung di atas papan grid isometric. Di awal setiap giliran, pemain mendapatkan 4 energy dan menarik sejumlah kartu dari deck. Berpindah ke tile sebelahnya membutuhkan 1 energy, sedangkan memainkan kartu dari tangan memakai energy sesuai biaya kartu. satu run berlangsung melewati 3 stage. sntar stage, sisa HP pemain tetap dibawa dan pemain masuk ke layar loot untuk memilih draft kartu ke dalam master deck atau mengupgrade kartu yang sudah ada.
- Kondisi Menang: Mengalahkan seluruh musuh di ketiga stage
- Kondisi Kalah: HP pemain mencapai 0

## How to Run
- Engine dan versi yang digunakan: Unity 6000.0.75f1
- lokasi build: /Build
Cara Menjalankan:
- Clone/download repository dan buka folder /Build" lalu "Jalankan Bleak Board.exe

## Technical Decisions
- Game State: alur permainan dibagi menjadi dua level, RunManager menyimpan state jangka panjang satu run sedangkan BattleManager mengatur state pertarungan.
- Pola Arsitektur: menggunakan Data-Driven ScriptableObject untuk kartu CardDat dan stage StageData, menggunakan Event-Driven agar seluruh UI terpisah dari logika gameplay
- Desain Sistem: memisahkan CardData dan CardInstance serta mengclone deck ke DeckManager tiap stage supaya aksi shuffle/discard selama battle tidak mengubah MasterDeck. Selain itu, GridManager membangun dictionary langsung dari Tilemap arena agar layout stage mudah diganti tanpa ubah kode.
- Yang Sengaja Tidak Dibuat: Tidak membangun efek kartu yang kompleks, tidak membuat A* pathfinding penuh, dan tidak memakai framework gameplay eksternal agar scope tetap terjaga rapi dalam batas waktu 5–7 hari.

## What I Would Do With More Time
- Menambah sistem efek kartu modular untuk kartu dengan multi-efek dan combo.
- Menambah collision damage pada kartu seperti shove
- Menerapkan A* pathfinding dan variasi pola serangan musuh/boss.
- Menambah fitur hapus kartu di layar Loot dan jalur map bercabang.
- Menambah feedback visual seperti angka damage/shield dan animasi kartu.


## Known Issues
incomplete feature
- belum memberikan damage tabrakan jika tile tujuan terhalang.
- pathfinding yg masih simple.

## Asset Credits
- SFX: Kenney (Casino Audio, RPG Audio, UI Audio).
- BGM: "Vampire's Piano" oleh TAD (OpenGameArt).
- Font: Courier Prime.
- Kartu, frame UI & ikon: Aset UI custom.