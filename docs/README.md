# EDGAJ Application Documentation

This folder contains documentation for the EDGAJ (Every Dollar Gets A Job) application.

## Class Diagram

### Files Available

1. **ClassDiagram.md** - Mermaid format class diagram
2. **ClassDiagram.puml** - PlantUML format class diagram

### How to View the Diagrams

#### Mermaid Diagram (ClassDiagram.md)

**Option 1: GitHub**
- Simply view the file on GitHub - Mermaid diagrams render automatically

**Option 2: VS Code**
1. Install "Markdown Preview Mermaid Support" extension
2. Open ClassDiagram.md
3. Press `Ctrl+Shift+V` (or `Cmd+Shift+V` on Mac) to preview
4. The diagram will render in the preview pane

**Option 3: Mermaid Live Editor**
1. Visit https://mermaid.live
2. Copy the code from ClassDiagram.md (between ```mermaid markers)
3. Paste into the editor
4. Export as PNG, SVG, or PDF if needed

**Option 4: Online Renderers**
- https://mermaid-js.github.io/mermaid-live-editor/
- https://mermaid.ink/ (for embedding URLs)

#### PlantUML Diagram (ClassDiagram.puml)

**Option 1: PlantUML Online Server**
1. Visit http://www.plantuml.com/plantuml/uml/
2. Copy the entire contents of ClassDiagram.puml
3. Paste into the editor
4. The diagram will render automatically
5. Export as PNG, SVG, or PDF

**Option 2: VS Code Extension**
1. Install "PlantUML" extension by jebbs
2. Open ClassDiagram.puml
3. Press `Alt+D` to preview
4. Or right-click and select "Preview Current Diagram"

**Option 3: Local Installation**
1. Install Java (required)
2. Download PlantUML JAR from http://plantuml.com/download
3. Run: `java -jar plantuml.jar ClassDiagram.puml`
4. This generates a PNG file

**Option 4: IntelliJ IDEA / Other IDEs**
- Most modern IDEs have built-in PlantUML support
- Install the PlantUML plugin if needed

## Diagram Contents

Both diagrams show:

1. **Inheritance Hierarchy**
   - BaseEntity (abstract base class)
   - UserProfile, Stock, Recommendation, SpendingProfile (derived classes)

2. **Strategy Pattern (Polymorphism)**
   - IRecommendationStrategy (interface)
   - ConservativeStrategy, ModerateStrategy, AggressiveStrategy (implementations)

3. **Service Classes (Encapsulation)**
   - AuthenticationService
   - UserProfileService
   - StockService
   - RecommendationService
   - ReportService

4. **Relationships**
   - Inheritance (BaseEntity → derived classes)
   - Implementation (Strategies → Interface)
   - Associations (UserProfile ↔ Recommendation ↔ Stock)
   - Dependencies (Services → DbContext, Services → Services)

## Key OOP Principles Demonstrated

- **Inheritance**: BaseEntity provides common properties to all models
- **Polymorphism**: Strategy pattern allows runtime algorithm selection
- **Encapsulation**: Service classes hide implementation details
- **Abstraction**: Interface defines contract without implementation

## Notes

- Both formats contain the same information
- Mermaid is better for GitHub/Markdown integration
- PlantUML offers more advanced diagramming features
- Choose the format that works best for your workflow

