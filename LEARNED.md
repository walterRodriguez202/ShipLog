1. Program.cs, including the new AddDbContext line
Open it and read the line Claude Code added.
Check: "What does builder.Services do, and why does AddDbContext have to come before Build()?"
builder.Services is the dependency injection container, where I register what can be injected into constructors. Build() finalizes it, so registrations have to come first."

2. Your three models
Check: "Why does Deployment have both ApplicationId and Application? What does the ? on string? do to the database column?"

The ID is the column I save; the object is what I read. Having both lets EF Core create a real foreign key. ? marks a field optional, which makes the column nullable.

3. The migration file (Migrations/..._InitialCreate.cs)
Read the Up() method. It's readable: a CreateTable for each model, the columns, and the foreign keys.
Check: "What's a migration, why do you commit it, and what's the __EFMigrationsHistory table for?"

A migration is a versioned, committed description of a schema change. Every environment applies the same migrations in order, and __EFMigrationsHistory tracks which ones each database has already run."

4. appsettings.json and the connection string
Check: "Where does the app get its database location, and how would you change it on a server without editing code?" (Answer: the ConnectionStrings__ShipLog environment variable.)

Check answer: "It comes from appsettings.json. On a server I override it with the ConnectionStrings__ShipLog environment variable, so the same build runs everywhere and only the configuration changes."
5. Pinned versions
Check: "Why pin EF Core to 10.0.15 instead of 10.*?" (Answer: so every build, including Jenkins builds, uses the same versions.)

So every build, including Jenkins builds, uses the same versions. Upgrades happen deliberately in a commit, not by surprise."