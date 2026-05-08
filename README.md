# Retirement Planner Application

A simple retirement planning application with a .NET Core backend and HTML/JavaScript frontend.

## Project Structure

```
/workspace
├── RetirementPlannerApi/          # .NET Core Backend
│   ├── Controllers/
│   │   └── RetirementController.cs
│   ├── Models/
│   │   └── RetirementModels.cs
│   ├── Properties/
│   │   └── launchSettings.json
│   ├── Program.cs
│   └── RetirementPlannerApi.csproj
└── RetirementPlannerFrontend/     # HTML Frontend
    └── index.html
```

## Features

### Backend (.NET Core 8.0)
- RESTful API endpoint for retirement calculations
- CORS enabled for frontend communication
- Compound interest calculations
- 4% withdrawal rule for retirement income estimation
- Input validation

### Frontend (HTML/CSS/JavaScript)
- Modern, responsive design with gradient styling
- Real-time form validation
- Interactive results display
- Loading states and error handling
- Success/warning status messages

## How to Run

### Prerequisites
- .NET 8.0 SDK or later
- A modern web browser

### Step 1: Start the Backend API

```bash
cd /workspace/RetirementPlannerApi
dotnet run
```

The API will start on `http://localhost:5000`

### Step 2: Open the Frontend

Open `/workspace/RetirementPlannerFrontend/index.html` in your web browser, or serve it using a local web server:

```bash
# Option 1: Using Python's built-in server
cd /workspace/RetirementPlannerFrontend
python -m http.server 8080

# Then open http://localhost:8080 in your browser
```

## API Endpoint

**POST** `/api/retirement/calculate`

### Request Body
```json
{
  "currentAge": 30,
  "retirementAge": 65,
  "currentSavings": 10000,
  "monthlyContribution": 500,
  "annualReturnRate": 0.07,
  "desiredRetirementIncome": 4000
}
```

### Response
```json
{
  "yearsToRetirement": 35,
  "projectedSavings": 1050000.00,
  "monthlyIncomeAtRetirement": 3500.00,
  "isOnTrack": false,
  "message": "Warning! You may need to save more..."
}
```

## Calculation Logic

1. **Years to Retirement**: `retirementAge - currentAge`
2. **Projected Savings**: Uses compound interest formula for both current savings and monthly contributions
3. **Monthly Income**: Based on the 4% withdrawal rule (annual withdrawal = 4% of total savings)
4. **Goal Status**: Compares projected monthly income against desired income

## Notes

- Annual return rate should be entered as a percentage (e.g., 7 for 7%)
- The 4% rule is a common retirement planning guideline suggesting you can withdraw 4% of your savings annually
- All monetary values are in USD
```

## Integrate with your tools

* [Set up project integrations](https://gitlab.com/jefnaj/retirement_planner/-/settings/integrations)

## Collaborate with your team

* [Invite team members and collaborators](https://docs.gitlab.com/user/project/members/)
* [Create a new merge request](https://docs.gitlab.com/user/project/merge_requests/creating_merge_requests/)
* [Automatically close issues from merge requests](https://docs.gitlab.com/user/project/issues/managing_issues/#closing-issues-automatically)
* [Enable merge request approvals](https://docs.gitlab.com/user/project/merge_requests/approvals/)
* [Set auto-merge](https://docs.gitlab.com/user/project/merge_requests/auto_merge/)

## Test and Deploy

Use the built-in continuous integration in GitLab.

* [Get started with GitLab CI/CD](https://docs.gitlab.com/ci/quick_start/)
* [Analyze your code for known vulnerabilities with Static Application Security Testing (SAST)](https://docs.gitlab.com/user/application_security/sast/)
* [Deploy to Kubernetes, Amazon EC2, or Amazon ECS using Auto Deploy](https://docs.gitlab.com/topics/autodevops/requirements/)
* [Use pull-based deployments for improved Kubernetes management](https://docs.gitlab.com/user/clusters/agent/)
* [Set up protected environments](https://docs.gitlab.com/ci/environments/protected_environments/)

***

# Editing this README

When you're ready to make this README your own, just edit this file and use the handy template below (or feel free to structure it however you want - this is just a starting point!). Thanks to [makeareadme.com](https://www.makeareadme.com/) for this template.

## Suggestions for a good README

Every project is different, so consider which of these sections apply to yours. The sections used in the template are suggestions for most open source projects. Also keep in mind that while a README can be too long and detailed, too long is better than too short. If you think your README is too long, consider utilizing another form of documentation rather than cutting out information.

## Name
Choose a self-explaining name for your project.

## Description
Let people know what your project can do specifically. Provide context and add a link to any reference visitors might be unfamiliar with. A list of Features or a Background subsection can also be added here. If there are alternatives to your project, this is a good place to list differentiating factors.

## Badges
On some READMEs, you may see small images that convey metadata, such as whether or not all the tests are passing for the project. You can use Shields to add some to your README. Many services also have instructions for adding a badge.

## Visuals
Depending on what you are making, it can be a good idea to include screenshots or even a video (you'll frequently see GIFs rather than actual videos). Tools like ttygif can help, but check out Asciinema for a more sophisticated method.

## Installation
Within a particular ecosystem, there may be a common way of installing things, such as using Yarn, NuGet, or Homebrew. However, consider the possibility that whoever is reading your README is a novice and would like more guidance. Listing specific steps helps remove ambiguity and gets people to using your project as quickly as possible. If it only runs in a specific context like a particular programming language version or operating system or has dependencies that have to be installed manually, also add a Requirements subsection.

## Usage
Use examples liberally, and show the expected output if you can. It's helpful to have inline the smallest example of usage that you can demonstrate, while providing links to more sophisticated examples if they are too long to reasonably include in the README.

## Support
Tell people where they can go to for help. It can be any combination of an issue tracker, a chat room, an email address, etc.

## Roadmap
If you have ideas for releases in the future, it is a good idea to list them in the README.

## Contributing
State if you are open to contributions and what your requirements are for accepting them.

For people who want to make changes to your project, it's helpful to have some documentation on how to get started. Perhaps there is a script that they should run or some environment variables that they need to set. Make these steps explicit. These instructions could also be useful to your future self.

You can also document commands to lint the code or run tests. These steps help to ensure high code quality and reduce the likelihood that the changes inadvertently break something. Having instructions for running tests is especially helpful if it requires external setup, such as starting a Selenium server for testing in a browser.

## Authors and acknowledgment
Show your appreciation to those who have contributed to the project.

## License
For open source projects, say how it is licensed.

## Project status
If you have run out of energy or time for your project, put a note at the top of the README saying that development has slowed down or stopped completely. Someone may choose to fork your project or volunteer to step in as a maintainer or owner, allowing your project to keep going. You can also make an explicit request for maintainers.
