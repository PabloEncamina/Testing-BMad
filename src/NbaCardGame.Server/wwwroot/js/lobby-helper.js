// Lobby Helper Functions
window.lobbyHelper = {
    dotNetRef: null,
    
    setDotNetReference(ref) {
        this.dotNetRef = ref;
        console.log('DotNet reference set:', ref);
    },
    
    async startGame() {
        console.log('JavaScript startGame called');
        if (this.dotNetRef) {
            console.log('Calling C# method via DotNet reference...');
            try {
                await this.dotNetRef.invokeMethodAsync('StartGameFromJS');
                console.log('C# method invoked successfully');
            } catch (error) {
                console.error('Error calling C# method:', error);
            }
        } else {
            console.error('DotNet reference not set!');
        }
    }
};
