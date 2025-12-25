# Trendyol Document Management Case

In this case, we expect you to develop a document management application for our internal usage.  

You are not required to connect your application to a database, dockerize it, write a web service, or use a framework. However, there is no restriction related to this. An application that reads the given commands from a file, executes each command individually, and writes the result of each command to an output file will be sufficient. The important criteria here are clean code, SOLID principles, design patterns, object-oriented design, unit testing, and, based on your experience level, present your skills using Domain-Driven Design (DDD). While writing the case, it will be helpful to write in a testable and extendable manner, preferably using Test-Driven Development (TDD) practices. 

**It will be beneficial not to start coding without reading the entire case.** Make sure that you read and understand the whole case before starting coding. Below are the key concepts and behaviors that explain the business:

## Directory
A directory is a node that can contain files and subdirectories. It can contain a maximum of **10** other files or directories. At the top of the file directory structure is the root directory **(/)**. The root directory does not have a parent directory and is automatically created when the application starts. The directory name can contain only alphanumeric characters, and the directory name cannot exceed **20** characters.

## Document  
A document is a node that only contains a string as content for this case. Documents are created as children of directories. Document names cannot exceed **23** characters and can contain alphanumeric characters except for the period **('.')** character. The document size, meaning the string content, cannot exceed **2MB**. Documents can be in one of three statuses: **DRAFT, REVIEW, and PUBLISHED**.

### DRAFT status
Every document is created in DRAFT status. Any operation can be performed on the document except that a new file cannot be created under the root directory or a DRAFT status file cannot be moved to the root directory. When a document in DRAFT status is approved, it transitions to REVIEW status.

### REVIEW status
When a document transitions to REVIEW status, it is locked. The document’s name cannot be changed. The document cannot be moved. The document cannot be deleted. Policies cannot be set. Actions that can be performed include viewing the document, approving it to move to PUBLISHED status, or rejecting it to move back to DRAFT status.

### PUBLISHED status
When a document is moved to PUBLISHED status, the document’s name can be changed, the document can be viewed, deleted, moved, and policies can be set, but the content cannot be changed. To achieve this, the make-draft command can be called to move it back to DRAFT status. When moved to DRAFT status, all set policies are canceled.

## Policy

Policies are rules that can grant various capabilities to documents and directories.

### Time-based action policy

This policy is set only on documents. When set, it ensures that no operations are performed outside of business hours **(between 18:00 and 09:00)**. It can only be listed. The ID of this policy is **111**.

### Undeletable node policy
This policy is set on both directories and documents. With this policy set, a document cannot be deleted. To delete it, the policy must be removed. The ID of this policy is **222**.

### Copy policy

This policy is set only on documents. When a document is moved to a path, instead of moving it, the old path’s file is retained, and a copy is created at the new path. The ID of this policy is **333**.

# Commands  
Below are the commands that can be used in the input file that your application will receive from the command line and the outputs that it will write to the output file.


**Description**
Lists the children of a path.

**Input**  
```  
{"command":"list","payload":{"path":string}}  
```  
**Example Input**
```  
{"command":"list","payload":{"path":"/HR/education"}}  
```  
**Output:**  
```  
{"result":boolean, "message": {"children": [{"id": int, "name": string, "type":"DIRECTORY|FILE", policies:[int]}]}}
```  

**Description**
Creates a new file at the specified path with the provided details.

**Input**  
```  
{"command":"create","payload":{"path":string, metadata: {"id": int, "name": string, "type":"DIRECTORY|FILE", policies:[int]}}}  
```  
**Example Input**
```  
{"command":"create","payload":{"path":"/HR/education", metadata: {"id": 132, "name": "Education notes.txt", "type":"FILE", policies:[333]}}}  
```  
**Output:**  
```  
{"result":boolean, "message": string}
```  

**Description**
Sets the content of a document.

**Input**  
```  
{"command":"set-content","payload":{"documentId":int, "content": string}}}  
```  
**Example Input**
```  
{"command":"set-content","payload":{"documentId":int, "content": "some content to save"}}}  
```  
**Output:**  
```  
{"result":boolean, "message": string}
```  

**Description**
Shows the content of a document.

**Input**  
```  
{"command":"get-content","payload":{"documentId":int}}}  
```  
**Output:**  
```  
{"result":boolean, "message": {"content": string}}
```  

**Description**
Deletes a node. A directory is deleted along with its subdirectory children.

**Input**  
```  
{"command":"delete","payload":{"documentId":int}}}  
```  
**Output:**  
```  
{"result":boolean, "message": {"content": string}}
```  

**Description**
Sets a policy on a node.

**Input**  
```  
{"command":"set-policy","payload":{"documentId":int, "policyId": int}}}  
```  
**Output:**  
```  
{"result":boolean, "message": string}
```  

**Description**
Moves a node from one path to another. A directory is moved along with its subdirectory children.

**Input**  
```  
{"command":"move","payload":{"from":string, "to":string}}}  
```  
**Example Input**
```  
{"command":"move","payload":{"from":"/HR/education/Education notes.txt", "to": "/HR"}}} 
```  
**Output:**  
```  
{"result":boolean, "message": string}
```  

**Description**
Approves the status of a document. 

**Input**  
```  
{"command":"approve","payload":{"documentId":int}}}  
```  
**Output:**  
```  
{"result":boolean, "message": string}
```  

**Description**
Rejects the status of a document.

**Input**  
```  
{"command":"reject","payload":{"documentId":int}}}  
```  
**Output:**  
```  
{"result":boolean, "message": string}
```  

**Description**
Moves a node in PUBLISHED status back to DRAFT status.

**Input**  
```  
{"command":"make-draft","payload":{"documentId":int}}}  
```  
**Output:**  
```  
{"result":boolean, "message": string}
```  
