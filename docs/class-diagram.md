# Klassdiagram

Första versionen. Uppdateras när designen ändras.

```mermaid
classDiagram
    class Menu {
        +Run()
    }
    class RecipeBook {
        +Add(recipe)
        +GetAll()
    }
    class Recipe {
        +Name
        +Portions
        +AddIngredient(ingredient)
    }
    class Ingredient {
        +Name
        +Amount
        +Unit
    }
    Menu --> RecipeBook
    RecipeBook o-- Recipe
    Recipe *-- Ingredient
```
