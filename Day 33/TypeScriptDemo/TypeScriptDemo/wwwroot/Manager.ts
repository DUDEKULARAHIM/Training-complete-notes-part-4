import { Employee } from "./Employee";

export class Manager extends Employee {
    project: string;
    location: string;
    constructor(eid: number, ename: string, sal: number, project: string, location: string) {
        super(eid, ename, sal);
        this.project = project;
        this.location = location;
    }
    printDetails() {
        super.printDetails();
        console.log("Project: " + this.project);
        console.log("Location: " + this.location);
    }
}