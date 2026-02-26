pipeline {
    agent any
    tools {
        dotnetsdk '8.0.x'  // configure in Jenkins global tools
    }
    stages {
        stage('Checkout') {
            steps {
                checkout scm
            }
        }
        stage('Restore') {
            steps {
                bat 'dotnet restore'
            }
        }
        stage('Build') {
            steps {
                bat 'dotnet build --configuration Release --no-restore'
            }
        }
        stage('Test') {
            steps {
                bat 'dotnet test --no-build --verbosity normal'
            }
        }
        stage('Publish') {
            steps {
                bat 'dotnet publish --configuration Release --output publish'
            }
        }
        stage('Archive') {
            steps {
                archiveArtifacts artifacts: 'publish/**/*', fingerprint: true
            }
        }
    }
}