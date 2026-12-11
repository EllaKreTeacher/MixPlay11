# MixPlay — step 09

Branch `course-steps` of MixPlay11: the project grown stage by stage, for the course
"יחידה שלישית לכיתה יא ללא י". This commit is the state of the project at the END of stage 09:

DAL + API: BaseDB opens connections, SongDB reads songs from MySQL, GET api/songs and api/songs/{id}

* Database: run `mixplay11_setup.sql` in MySQL Workbench (once — it is the same file in every step).
* Password: put yours in `MixPlayAPI/appsettings.json`, or (better) in User Secrets.
* Run: from step 09 on, start MixPlayAPI and MixPlayView together (Configure Startup Projects -> Multiple).

Other steps: `git checkout step-05` ... `git checkout step-17`  (step-15 = finished project, step-17 = + MAUI bonus).
