# First steps

[[_TOC_]]

## Introduction

This document covers the initial start-up of the Project Application Portal, the customisation to your own needs in order to integrate this seamlessly into your processes and an overview of the main functions.

## Prerequisites

To be able to use PAP to its full extent, the following prerequisites are necessary:

* Use the [Quick Start Guide](QUICKSTART.md) and consult [Installation dacumentation](INSTALLATION.md)
* Catalogue of sample types
Adapt the catalogue of available sample types to your requirements. See [Extend PAP](EXTEND_PAP.md).
* Catalogue of institutes
Extend the catalogue of institutes or facilities to link them to a project request. See [Extend PAP](EXTEND_PAP.md).
* Customise the descriptions for samples, data and data & samples (the view after you want to create a new request).
The standard installation contains text names and labelling that you can adapt to your individual setting. See [Extend PAP](EXTEND_PAP.md).

## First start and calling up the application page

### Browser

To use PAP, you can use all common browsers in the current version as of November 2025.

### Main page, navigation menu and important areas

The first time you open the page, you will be taken to the PAP login dialogue. Use the initial admin e-mail address and password you entered during installation.

This will take you to the main page of the application.

![main page](images/PAP-startseite.PNG)

The main page can be accessed at any time by clicking on the house symbol. The main page contains all the important jump options. On the left-hand side is the main navigation, which generates a menu according to your rights. The menu bar at the top of the window is reserved for language selection, the user profile area and logout. In the centre of the page you can use (quick) jump options to frequently used functions.

### Profile area

In the profile area (link to your name in the top menu bar) you will find all the options for changing your user profile. This includes:

* Master data (first and last name, academic title, telephone number)
* E-mail (e-mail address, for local, not AD accounts)
* Authentication (two-factor authentication via email or Authenticator app)
* Password (for local, not AD accounts)

![profile area](images/PAP-profilbereich.PNG)

## First steps with user accounts and authentication

You have successfully logged in with the initial admin account. This admin account is by definition a local account.
Please change the initial password and your first and last name before continuing.

### Roles and authorisations

Your current role is _administrator_, and the initial account is a system administrator. PAP comes with the roles
Requester, Coordinator, Committee, Administrator and Integration (for interfaces). In the menu
_Administration -> Roles_ roles can be created and edited with their permissions and their assignment level.

A permission is the scope of a user's access to a resource in the application (e.g. `Projects.View`) and a role is a
bundle of permissions. A user holds roles per tenant; for actions on a request PAP also checks the relationship to the
project (requester, assigned coordinator or committee member) and its state. Details: [ADMIN_GUIDE.md](ADMIN_GUIDE.md).

Authorisations are also inherently linked to the assignment to a tenant (visibility of data).
A tenant is the logical separation of PAP projects and users within the application.
It is realised as a property of a PAP project and user, whereby users can be assigned to several tenants.
This controls the visibility, i.e. the general access, of users to PAP projects and the associated users involved.

Biobank (Biobank stuff), DIZ (DIZ stuff) and BioDIZ (as a hybrid form) are delivered as standard tenants.

### Registration and User Approval

PAP now uses an extended *Easy Login / Easy Register* mechanism, which
simplifies onboarding and eliminates most manual approval steps. The
registration process depends on whether a user belongs to an **Active
Directory (AD) organisation** or not. New users get by default a configured standard role.

#### Login & Registration Flow

##### 1. Initial Login Prompt

After starting the application, the user is presented with a login
dialog asking only for **Username or e-mail address**.

PAP then determines automatically which authentication method applies.

#### 2. Automatic Handling for AD Users (Easy Login / Easy Register)

If the entered username or e-mail address belongs to a supported **AD
organisation**, the following applies:

1.  PAP checks whether a corresponding PAP user account already exists.
2.  **If no account exists**, PAP automatically creates and activates
    one.
3.  The user can **immediately access the application** without any
    confirmation or approval step.

This means:
- **AD users do not need to register manually**\
- **Approval by a coordinator is no longer required for AD users**
- **All information is retrieved by active directory to prefill the users masterdata**

#### 3. Registration for Non-AD Users (Classic Registration Process)

If the user is *not* part of an AD organisation:

1.  The user is presented a classic registration form.
2.  The user enters:
    -   E-mail address
    -   Password
    -   Password confirmation
3.  The system sends a **confirmation e-mail** containing an activation
    link.
4.  After confirmation:
    -   Coordinators or administrators are notified automatically.
    -   The user remains in a *pending approval* state until a
        coordinator/admin approves them.

Non-AD users cannot enter first and lastname during registration to simplify the process. By the process they get as lastname their email adress, the firstname remains empty.
After log in for the first time, the user can set their name and first name in their profile area.

#### 4. Approval of Non-AD Users (Coordinator/Admin)

Coordinators or administrators manage new non-AD users via\
**Administration → New Users**

The list displays all users pending approval.

For each user:

1.  Open **Details** via the *Action* column.
2.  Review user data.
3.  Click **Approve** to grant access.
4.  In the *Approve User* dialog, define:
    -   **Roles**
    -   **Tenants**
5.  Confirm with **Approve**.

After release, the user can log in and work according to their assigned
role.

#### 5. Manual User Creation by Coordinators/Admins

Users with the predefined roles **Coordination** or **Administration** may also
create new users manually:

-   This uses the same easy register mechanism as described above.
-   Coordinators / Admins can directly assign **roles** and **tenants**
    during or after creation.

## Central functions and processes

In order to use PAP effectively, the **basic processes and functions** are described above.

### Requests and PAP projects

A `request` is a request for data and/or samples relating to a scientific question as part of a research project.
A `PAP project` represents the framework of all processes in the context of an request.

### Processes

The generic processes for requests for data and samples have been implemented in the Project Application Portal. These can be found in the statuses and corresponding transitions shown below.

![state diagram](images/PAP-machine.png)

### Creating an request

You can initiate an request via the quick jump on the main page or the menu in _My projects_ and _Create project request_.

You must then specify the type of request. This depends on the available tenants within PAP. In the current version, sample, data and sample & data requests (as a mixed form) are integrated.

![choose kind of request](images/PAP-anfrageart.PNG)

In this example, we have selected a sample request. However, **every request** begins with the entry of the project master data.

![enter project masterdata](images/PAP-stammdaten.PNG)

The tenant-specific view (form) is then displayed. In this case, enter the desired samples.

![choose samples](images/PAP-anfrage-proben.PNG)

After specifying the samples, all the information in the request can be checked again on the overview page and adjusted if necessary. If all the data is correct, the request can be sent by clicking on _Start request_.

![send request](images/PAP-anfrage-proben-absenden.PNG)

> As long as the request is in _Draft_ status, all values can be changed and the request can also be deleted. You can see this in PAP using the `Delete` option in the project overview.

The status of the request changes according to the transitions shown in the [State transition diagram](#processes).

### Accepting a request

Once a request has been sent, all registered users (of the tenant of the request) with the right to process requests are informed. Any user from this pool can view and initially check the request.

![accept request](images/PAP-anfrage-neu-init.PNG)

A responsible coordinator and deputy coordinator must then be appointed.

![choose responsible coordinators](images/PAP-anfrage-neu-assign-coord.PNG)

These users then check the request and can update the status of the request accordingly. This also includes the request for correction to the requester as well as the premature rejection of the request.

### Forwarding to the voting committee

If a request requires a vote, the coordinator can define a corresponding committee of users under _Assign gremium_.

![assign gremium](images/PAP-anfrage-neu-assign-committee.PNG)

The committee members are then informed by e-mail to vote on the feasibility of this request.

### Voting and further processing of the request

The committee members have a separate voting area where they can view all project information and therefore have access to all the information they need to vote on a request. The committee can also use the integrated chat to communicate with each other about the request and use this voting page as a communication platform.

> This Communication is only visible to the committee.

![gremium vote](images/PAP-anfrage-neu-committee-vote.PNG)

As soon as all committee members have voted, the coordinator can further control the course of the request, i.e. reject (including with a request for correction) or approve the request according to the committee's decision.

### Completion of the request

In PAP, the delivery can be documented for an authorised request. This shows the requested samples or data according to the tenant and the coordinator can specify which data or samples have left the respective institution.

![document delivery](images/PAP-anfrage-neu-coord-document-delivery.PNG)

The request can then be completed with _Complete_.

![complete request](images/PAP-anfrage-neu-coord-finish.PNG)

### Reopening a request (subsequent request)

Once an active request has been completed, it can be `reopened` as long as it is not in `archived` status. This is particularly important for follow-up requests for a PAP project.

![reopen request](images/PAP-anfrage-proben-may-reinitiate.PNG)

> In this case, it is no longer necessary to enter project master data.

The request process is then run through again.

### FAQs

[FAQs](FAQ.md)

### Further documentation and support

Please visit [main page](README.md)